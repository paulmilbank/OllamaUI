using System;
using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Layout;

namespace OllamaUI.Converters;

public sealed class BooleanToHorizontalAlignmentConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is true)
        {
            return HorizontalAlignment.Right;
        }

        return HorizontalAlignment.Left;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}
