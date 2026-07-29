using Avalonia.Data.Converters;
using Avalonia.Media;
using System;
using System.Globalization;

namespace Game2048.Converters
{
    public class TextColorConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is int val)
            {
                // Для маленьких чисел - ЧЁРНЫЙ, для больших - БЕЛЫЙ
                if (val == 2 || val == 4 || val == 8 || val == 16)
                    return new SolidColorBrush(Colors.Black);
                else
                    return new SolidColorBrush(Colors.White);
            }
            return new SolidColorBrush(Colors.Black);
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
