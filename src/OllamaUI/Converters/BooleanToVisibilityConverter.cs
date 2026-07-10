using System;
using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Data;

namespace OllamaUI.Converters;

public sealed class BooleanToVisibilityConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var isVisible = value is true;
        var inverted = parameter?.ToString()?.Equals("Inverted", StringComparison.OrdinalIgnoreCase) == true;

        if (inverted)
        {
            isVisible = !isVisible;
        }

        return isVisible;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var inverted = parameter?.ToString()?.Equals("Inverted", StringComparison.OrdinalIgnoreCase) == true;

        if (value is bool visible)
        {
            return inverted ? !visible : visible;
        }

        return BindingOperations.DoNothing;
    }
}
