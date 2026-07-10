using System.ComponentModel;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using OllamaUI.Services;
using OllamaUI.ViewModels;

namespace OllamaUI;

public partial class MainWindow : Window
{
	private readonly MainWindowViewModel _viewModel;

	public MainWindow()
	{
		InitializeComponent();
		_viewModel = new MainWindowViewModel(new OllamaChatService(), new OllamaModelPickerService());
		_viewModel.PropertyChanged += OnViewModelPropertyChanged;
		_viewModel.Messages.CollectionChanged += OnMessagesCollectionChanged;
		DataContext = _viewModel;
		SetSendingState(_viewModel.IsSending);
	}

	private void OnApplySettingsClick(object? sender, RoutedEventArgs e)
	{
		_viewModel.TryApplySettings();
	}

	private async void OnSendClick(object? sender, RoutedEventArgs e)
	{
		await _viewModel.SendPromptAsync();
	}

	private async void OnPromptKeyDown(object? sender, KeyEventArgs e)
	{
		if (e.Key != Key.Enter)
		{
			return;
		}

		if (e.KeyModifiers.HasFlag(KeyModifiers.Shift))
		{
			var text = PromptTextBox.Text ?? string.Empty;
			var index = PromptTextBox.CaretIndex;
			PromptTextBox.Text = text.Insert(index, Environment.NewLine);
			PromptTextBox.CaretIndex = index + Environment.NewLine.Length;
			e.Handled = true;
			return;
		}

		e.Handled = true;
		await _viewModel.SendPromptAsync();
	}

	private void OnClearClick(object? sender, RoutedEventArgs e)
	{
		_viewModel.Clear();
	}

	private void OnCloseClick(object? sender, RoutedEventArgs e)
	{
		Close();
	}

	private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == nameof(MainWindowViewModel.IsSending))
		{
			SetSendingState(_viewModel.IsSending);
		}
	}

	private void OnMessagesCollectionChanged(object? sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
	{
		if (e.NewItems is not null)
		{
			foreach (var item in e.NewItems)
			{
				if (item is System.ComponentModel.INotifyPropertyChanged message)
				{
					message.PropertyChanged += OnMessagePropertyChanged;
				}
			}
		}

		if (e.OldItems is not null)
		{
			foreach (var item in e.OldItems)
			{
				if (item is System.ComponentModel.INotifyPropertyChanged message)
				{
					message.PropertyChanged -= OnMessagePropertyChanged;
				}
			}
		}

		ChatScrollViewer.ScrollToEnd();
	}

	private void OnMessagePropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
	{
		ChatScrollViewer.ScrollToEnd();
	}

	private void SetSendingState(bool isSending)
	{
		SendButton.IsEnabled = !isSending;
		ApplySettingsButton.IsEnabled = !isSending;
		EndpointTextBox.IsEnabled = !isSending;
		ModelComboBox.IsEnabled = !isSending;
		PromptTextBox.IsEnabled = !isSending;
		ClearButton.IsEnabled = !isSending;
	}
}
