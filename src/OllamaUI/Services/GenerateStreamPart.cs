namespace OllamaUI.Services;

public sealed class GenerateStreamPart
{
    public required string Content { get; init; }
    public required bool IsThinking { get; init; }
}
