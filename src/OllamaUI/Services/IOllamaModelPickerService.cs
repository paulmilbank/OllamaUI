using System.Collections.Generic;
using System.Threading;

namespace OllamaUI.Services;

public interface IOllamaModelPickerService
{
    IAsyncEnumerable<string> GetAvailableModelsAsync(
        string endpoint,
        CancellationToken cancellationToken = default);

    string? GetDefaultModel();
}