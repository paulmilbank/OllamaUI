using System;
using System.Collections.Generic;
using System.Globalization;
using Avalonia.Data.Converters;

namespace OllamaUI.Converters;

public sealed class ButtonStackHeightConverter : IMultiValueConverter
{
    public object Convert(IList<object?> values, Type targetType, object? parameter, CultureInfo culture)
    {
        var total = 0.0;

        foreach (var value in values)
        {
            if (value is double d)
            {
                total += d;
            }
            else if (value is float f)
            {
                total += f;
            }
            else if (value is int i)
            {
                total += i;
            }
        }

        return total;
    }

    public object[] ConvertBack(object value, Type[] targetTypes, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}
