namespace Visanion.Modules.Interviews.Infrastructure.Speech;

internal sealed class SpeechOptions
{
    internal const string SectionName = "Interviews:Speech";

    public string TranscriptionModel { get; init; } = string.Empty;

    public string TranscriptionInstruction { get; init; } = string.Empty;

    public int TranscriptionMaxOutputTokens { get; init; } = 2048;

    public string SpeechModel { get; init; } = string.Empty;

    public string Voice { get; init; } = string.Empty;

    public int TimeoutSeconds { get; init; } = 60;

    public string LiveModel { get; init; } = string.Empty;

    public string LiveVoice { get; init; } = string.Empty;

    public int LiveSilenceMilliseconds { get; init; } = 800;

    public string LiveEndOfSpeechSensitivity { get; init; } = string.Empty;

    public string LiveDeliveryInstruction { get; init; } = string.Empty;

    public string LiveSessionInstruction { get; init; } = string.Empty;

    public string LiveConclusionToolDescription { get; init; } = string.Empty;

    public string LiveConductToolDescription { get; init; } = string.Empty;

    public string LiveDiscussionInstruction { get; init; } = string.Empty;
}
