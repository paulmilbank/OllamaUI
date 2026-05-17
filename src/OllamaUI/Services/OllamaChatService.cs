using System;
using System.Collections.Generic;
using System.Threading;
using OllamaSharp;
using OllamaSharp.Models;

namespace OllamaUI.Services;

public sealed class OllamaChatService : IOllamaChatService
{
	public async IAsyncEnumerable<string> GenerateStreamAsync(
		string endpoint,
		string model,
		string prompt,
		[System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
	{
		var normalizedEndpoint = endpoint.TrimEnd('/');
		var client = new OllamaApiClient(new Uri(normalizedEndpoint))
		{
			SelectedModel = model.Trim()
		};

		var request = new GenerateRequest
		{
			Model = client.SelectedModel,
			Think = true,
			Prompt = prompt,
			Stream = true
		};

		await foreach (var part in client.GenerateAsync(request).WithCancellation(cancellationToken))
		{
			if (part?.Thinking is not null)
			{
				yield return part.Thinking;
			}

			if (part?.Response is null)
			{
				continue;
			}

			yield return part.Response;
		}
	}
}