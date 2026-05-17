using System.Collections.Generic;
using System.Threading;

namespace OllamaUI.Services;

public interface IOllamaChatService
{
	IAsyncEnumerable<string> GenerateStreamAsync(
		string endpoint,
		string model,
		string prompt,
		CancellationToken cancellationToken = default);
}