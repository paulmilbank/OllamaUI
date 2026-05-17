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
		if (e.Key == Key.Enter && e.KeyModifiers.HasFlag(KeyModifiers.Control))
		{
			e.Handled = true;
			await _viewModel.SendPromptAsync();
		}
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

		if (e.PropertyName == nameof(MainWindowViewModel.Response))
		{
			ResponseTextBox.CaretIndex = ResponseTextBox.Text?.Length ?? 0;
		}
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
