namespace Visanion.Modules.Interviews.Infrastructure.Speech;

using System.Buffers.Binary;
using System.Globalization;
using System.Text;

internal static class WavFile
{
    internal const string ContentType = "audio/wav";

    private const int DefaultSampleRate = 24000;
    private const short Channels = 1;
    private const short BitsPerSample = 16;
    private const int HeaderSize = 44;
    private const string RateParameter = "rate=";

    internal static byte[] FromPcm(byte[] pcm, string? mimeType)
    {
        var sampleRate = SampleRate(mimeType);
        var blockAlign = (short)(Channels * BitsPerSample / 8);
        var wav = new byte[HeaderSize + pcm.Length];
        var header = wav.AsSpan();

        Encoding.ASCII.GetBytes("RIFF").CopyTo(header);
        BinaryPrimitives.WriteInt32LittleEndian(header[4..], HeaderSize - 8 + pcm.Length);
        Encoding.ASCII.GetBytes("WAVEfmt ").CopyTo(header[8..]);
        BinaryPrimitives.WriteInt32LittleEndian(header[16..], 16);
        BinaryPrimitives.WriteInt16LittleEndian(header[20..], 1);
        BinaryPrimitives.WriteInt16LittleEndian(header[22..], Channels);
        BinaryPrimitives.WriteInt32LittleEndian(header[24..], sampleRate);
        BinaryPrimitives.WriteInt32LittleEndian(header[28..], sampleRate * blockAlign);
        BinaryPrimitives.WriteInt16LittleEndian(header[32..], blockAlign);
        BinaryPrimitives.WriteInt16LittleEndian(header[34..], BitsPerSample);
        Encoding.ASCII.GetBytes("data").CopyTo(header[36..]);
        BinaryPrimitives.WriteInt32LittleEndian(header[40..], pcm.Length);
        pcm.CopyTo(header[HeaderSize..]);

        return wav;
    }

    private static int SampleRate(string? mimeType)
    {
        var rate = mimeType?
            .Split(';')
            .Select(parameter => parameter.Trim())
            .FirstOrDefault(parameter => parameter.StartsWith(RateParameter, StringComparison.OrdinalIgnoreCase));

        return rate is not null && int.TryParse(rate[RateParameter.Length..], NumberStyles.Integer, CultureInfo.InvariantCulture, out var value)
            ? value
            : DefaultSampleRate;
    }
}
