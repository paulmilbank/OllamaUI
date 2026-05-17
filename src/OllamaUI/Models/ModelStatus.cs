namespace OllamaUI.Models;

public sealed class ModelStatus
{
    public string Name { get; init; } = string.Empty;
    public ModelState State { get; init; }
}

public enum ModelState
{
    Starting,
    Running,
    Stopping,
    Stopped,
}