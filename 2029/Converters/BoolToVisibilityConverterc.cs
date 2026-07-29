using Avalonia.Data.Converters;
using System;
using System.Globalization;

namespace Game2048.Converters
{
    public class BoolToVisibilityConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is bool b)
            {
                // 0 = Visible, 1 = Collapsed (в Avalonia)
                return b ? 0 : 1;
            }
            return 1;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
