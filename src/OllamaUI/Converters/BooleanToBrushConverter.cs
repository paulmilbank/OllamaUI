using System;
using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media;

namespace OllamaUI.Converters;

public sealed class BooleanToBrushConverter : IValueConverter
{
    public required IBrush TrueValue { get; set; }
    public required IBrush FalseValue { get; set; }

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is true)
        {
            return TrueValue;
        }

        return FalseValue;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}
