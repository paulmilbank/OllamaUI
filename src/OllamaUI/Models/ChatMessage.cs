using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace OllamaUI.Models;

public sealed class ChatMessage : INotifyPropertyChanged
{
    private string _content = string.Empty;
    private bool _isExpanded = true;

    public required string Content
    {
        get => _content;
        set
        {
            if (_content != value)
            {
                _content = value;
                OnPropertyChanged();
            }
        }
    }

    public required bool IsUser { get; init; }

    public bool IsThinking { get; init; }

    public bool IsExpanded
    {
        get => _isExpanded;
        set
        {
            if (_isExpanded != value)
            {
                _isExpanded = value;
                OnPropertyChanged();
            }
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
