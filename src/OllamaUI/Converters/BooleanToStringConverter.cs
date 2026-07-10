using System;
using System.Globalization;
using Avalonia.Data.Converters;

namespace OllamaUI.Converters;

public sealed class BooleanToStringConverter : IValueConverter
{
    public required string TrueValue { get; set; } = string.Empty;
    public required string FalseValue { get; set; } = string.Empty;

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value is true ? TrueValue : FalseValue;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}
