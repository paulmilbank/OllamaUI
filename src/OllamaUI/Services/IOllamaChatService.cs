using System.Collections.Generic;
using System.Threading;

namespace OllamaUI.Services;

public interface IOllamaChatService
{
	IAsyncEnumerable<GenerateStreamPart> GenerateStreamAsync(
		string endpoint,
		string model,
		string prompt,
		CancellationToken cancellationToken = default);
}