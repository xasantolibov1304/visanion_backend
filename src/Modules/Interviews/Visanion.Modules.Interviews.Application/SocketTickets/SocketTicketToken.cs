namespace Visanion.Modules.Interviews.Application.SocketTickets;

using System.Buffers.Text;
using System.Security.Cryptography;
using System.Text;

internal static class SocketTicketToken
{
    internal const int MaxLength = 128;

    private const int RandomBytes = 32;

    internal static string Generate() => Base64Url.EncodeToString(RandomNumberGenerator.GetBytes(RandomBytes));

    internal static string Hash(string token) => Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
}
