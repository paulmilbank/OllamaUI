using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using OllamaSharp;
using OllamaSharp.Models;
using OllamaUI.Models;

namespace OllamaUI.Services;

public sealed class OllamaModelPickerService : IOllamaModelPickerService
{
    private OllamaApiClient _client;
    private string _model;

    public OllamaModelPickerService()
    {
        _model = Environment.GetEnvironmentVariable("OLLAMA_MODEL") ?? "gemma4:E2B";
        _client = new OllamaApiClient(new Uri(Environment.GetEnvironmentVariable("OLLAMA_ENDPOINT") ?? "http://localhost:11434"))
        {
            SelectedModel = _model
        };
    }

    public string Model
    {
        get => _model;
        set => _model = value;
    }

    public string? GetDefaultModel()
    {
        return _model;
    }

    public async IAsyncEnumerable<string> GetAvailableModelsAsync(
        string endpoint,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var normalizedEndpoint = endpoint.TrimEnd('/');

        var localModels = await _client.ListLocalModelsAsync(cancellationToken);

        foreach (var model in localModels)
        {
            if (string.IsNullOrWhiteSpace(model?.Name))
            {
                continue;
            }

            yield return model.Name;
        }
    }

    public async Task<ModelStatus> GetModelStatusAsync(string modelName, CancellationToken cancellationToken = default)
    {

        var localModels = await _client.ListRunningModelsAsync(cancellationToken);

        foreach (var model in localModels)
        {
            if (string.IsNullOrWhiteSpace(model?.Name))
            {
                continue;
            }

            if (model.Name == modelName)
            {
                return new ModelStatus
                {
                    Name = model.Name,
                    State = ModelState.Running
                };
            }
        }

        return new ModelStatus
        {
            Name = modelName,
            State = ModelState.Stopped
        };
    }
}