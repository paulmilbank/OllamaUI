using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Threading.Tasks;
using OllamaUI.Models;
using OllamaUI.Services;

namespace OllamaUI.ViewModels;

public sealed class MainWindowViewModel : ViewModelBase
{
	private readonly IOllamaChatService _chatService;
	private readonly IOllamaModelPickerService _modelService;
	private readonly ObservableCollection<string> _availableModels = new();
	private readonly ObservableCollection<ChatMessage> _messages = new();
	private string _endpoint;
	private string _model;
	private string _prompt = string.Empty;
	private string _status = "Ready";
	private bool _isSending;

	public MainWindowViewModel(IOllamaChatService chatService, IOllamaModelPickerService modelPickerService)
	{
		_chatService = chatService;
		_modelService = modelPickerService;
		_endpoint = Environment.GetEnvironmentVariable("OLLAMA_ENDPOINT") ?? "http://localhost:11434";
		_model = _modelService.GetDefaultModel() ?? "gemma4:E2B";

		_ = RefreshAvailableModelsAsync();
	}

	public string Endpoint
	{
		get => _endpoint;
		set
		{
			if (SetProperty(ref _endpoint, value))
			{
				_ = RefreshAvailableModelsAsync();
			}
		}
	}

	public string Model
	{
		get => _model;
		set => SetProperty(ref _model, value);
	}

	public ObservableCollection<string> AvailableModels => _availableModels;

	public string Prompt
	{
		get => _prompt;
		set => SetProperty(ref _prompt, value);
	}

	public ObservableCollection<ChatMessage> Messages => _messages;

	public string Status
	{
		get => _status;
		private set => SetProperty(ref _status, value);
	}

	public bool IsSending
	{
		get => _isSending;
		private set => SetProperty(ref _isSending, value);
	}

	public bool TryApplySettings()
	{
		if (!TryValidateSettings(out var uri, out var error))
		{
			Status = error;
			return false;
		}

		Status = $"Connected to {uri} with model '{Model.Trim()}'.";
		return true;
	}

	private async Task RefreshAvailableModelsAsync()
	{
		try
		{
			var discoveredModels = new List<string>();

			await foreach (var modelName in _modelService.GetAvailableModelsAsync((_endpoint ?? string.Empty).Trim()))
			{
				discoveredModels.Add(modelName);
			}

			_availableModels.Clear();
			foreach (var modelName in discoveredModels)
			{
				_availableModels.Add(modelName);
			}

			if (_availableModels.Count > 0 && string.IsNullOrWhiteSpace(_model))
			{
				Model = _availableModels[0];
			}
		}
		catch
		{
			// Keep existing status text and model when discovery fails.
		}
	}

	public void Clear()
	{
		Messages.Clear();
		Prompt = string.Empty;
		Status = "Cleared chat history.";
	}

	public async Task SendPromptAsync()
	{
		if (IsSending)
		{
			return;
		}

		var prompt = (Prompt ?? string.Empty).Trim();
		if (string.IsNullOrWhiteSpace(prompt))
		{
			Status = "Enter a prompt before sending.";
			return;
		}

		if (!TryValidateSettings(out _, out var error))
		{
			Status = error;
			return;
		}

		IsSending = true;
		Messages.Add(new ChatMessage { Content = prompt, IsUser = true });
		var thinkingMessage = new ChatMessage { Content = string.Empty, IsUser = false, IsThinking = true };
		Messages.Add(thinkingMessage);
		var assistantMessage = new ChatMessage { Content = string.Empty, IsUser = false };
		Messages.Add(assistantMessage);
		Prompt = string.Empty;
		Status = "Streaming response...";

		try
		{
			var thinkingBuilder = new StringBuilder();
			var responseBuilder = new StringBuilder();

			var responseStarted = false;

			await foreach (var part in _chatService.GenerateStreamAsync(Endpoint.Trim(), Model.Trim(), prompt))
			{
				if (part.IsThinking)
				{
					thinkingBuilder.Append(part.Content);
					thinkingMessage.Content = thinkingBuilder.ToString();
				}
				else
				{
					if (!responseStarted)
					{
						responseStarted = true;
						thinkingMessage.IsExpanded = false;
					}

					responseBuilder.Append(part.Content);
					assistantMessage.Content = responseBuilder.ToString();
				}
			}

			if (thinkingBuilder.Length == 0)
			{
				Messages.Remove(thinkingMessage);
			}

			if (responseBuilder.Length == 0)
			{
				assistantMessage.Content = "(No response text returned)";
			}

			Status = "Response received.";
		}
		catch (Exception ex)
		{
			thinkingMessage.IsExpanded = false;
			assistantMessage.Content = $"Request failed: {ex.Message}";
			Status = "Error";
		}
		finally
		{
			IsSending = false;
		}
	}

	private bool TryValidateSettings(out Uri? uri, out string error)
	{
		uri = null;
		error = string.Empty;

		var endpoint = (Endpoint ?? string.Empty).Trim();
		if (string.IsNullOrWhiteSpace(endpoint))
		{
			error = "Endpoint is required.";
			return false;
		}

		var model = (Model ?? string.Empty).Trim();
		if (string.IsNullOrWhiteSpace(model))
		{
			error = "Model is required.";
			return false;
		}

		if (!Uri.TryCreate(endpoint, UriKind.Absolute, out var parsedUri))
		{
			error = "Endpoint must be a valid absolute URL.";
			return false;
		}

		uri = parsedUri;
		return true;
	}
}