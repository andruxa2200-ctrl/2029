using Avalonia.Data.Converters;
using Avalonia.Media;
using System;
using System.Globalization;

namespace Game2048.Converters
{
    public class TileValueToBrushConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            // ОТЛАДКА: пишем в консоль, чтобы увидеть, вызывается ли конвертер
            System.Diagnostics.Debug.WriteLine($"TileValueToBrushConverter: value = {value}");

            if (value is int val)
            {

                switch (val)
                {
                    case 0: return new SolidColorBrush(Color.FromRgb(200, 200, 200)); // Светло-серый
                    case 2: return new SolidColorBrush(Color.FromRgb(238, 228, 218)); // Бежевый
                    case 4: return new SolidColorBrush(Color.FromRgb(237, 224, 200)); // Светло-бежевый
                    case 8: return new SolidColorBrush(Color.FromRgb(242, 177, 121)); // Оранжевый
                    case 16: return new SolidColorBrush(Color.FromRgb(245, 149, 99)); // Ярко-оранжевый
                    case 32: return new SolidColorBrush(Color.FromRgb(246, 124, 95)); // Красно-оранжевый
                    case 64: return new SolidColorBrush(Color.FromRgb(246, 94, 59));  // Красный
                    case 128: return new SolidColorBrush(Color.FromRgb(237, 207, 114)); // Жёлтый
                    case 256: return new SolidColorBrush(Color.FromRgb(237, 204, 97)); // Ярко-жёлтый
                    case 512: return new SolidColorBrush(Color.FromRgb(237, 200, 80)); // Золотой
                    case 1024: return new SolidColorBrush(Color.FromRgb(237, 197, 63)); // Тёмно-золотой
                    case 2048: return new SolidColorBrush(Color.FromRgb(237, 194, 46)); // Огненно-жёлтый
                    default: return new SolidColorBrush(Color.FromRgb(60, 58, 50)); // Тёмно-серый
                }
            }
            return new SolidColorBrush(Color.FromRgb(200, 200, 200));
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}