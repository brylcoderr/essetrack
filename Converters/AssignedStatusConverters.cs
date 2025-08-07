using System;
using System.Windows.Data;
using System.Windows.Media;

namespace Front_essetrack.Converters
{
    public class AssignedStatusBackgroundConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            return value?.ToString().ToLower() switch
            {
                "started" => new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FEF3C7")), // Jaune clair
                "completed" => new SolidColorBrush((Color)ColorConverter.ConvertFromString("#DCFCE7")), // Vert clair
                _ => new SolidColorBrush(Colors.Transparent)
            };
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class AssignedStatusForegroundConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            return value?.ToString().ToLower() switch
            {
                "started" => new SolidColorBrush((Color)ColorConverter.ConvertFromString("#D97706")), // Jaune foncé
                "completed" => new SolidColorBrush((Color)ColorConverter.ConvertFromString("#16A34A")), // Vert foncé
                _ => new SolidColorBrush((Color)ColorConverter.ConvertFromString("#64748B"))
            };
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
} 