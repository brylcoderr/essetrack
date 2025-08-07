using System;
using System.Windows.Data;
using System.Windows.Media;

namespace Front_essetrack.Converters
{
    public class StatusBackgroundConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            return value?.ToString().ToLower() switch
            {
                "started" => new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FEF3C7")),  // Jaune clair
                "in progress" => new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FEF3C7")),  // Jaune clair
                "in-progress" => new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FEF3C7")),  // Jaune clair
                "completed" => new SolidColorBrush((Color)ColorConverter.ConvertFromString("#DCFCE7")),  // Vert clair
                "finished" => new SolidColorBrush((Color)ColorConverter.ConvertFromString("#DCFCE7")),  // Vert clair
                "new" => new SolidColorBrush((Color)ColorConverter.ConvertFromString("#DBEAFE")), // Bleu clair
                _ => new SolidColorBrush(Colors.Transparent)
            };
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class StatusForegroundConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            return value?.ToString().ToLower() switch
            {
                "started" => new SolidColorBrush((Color)ColorConverter.ConvertFromString("#D97706")),  // Jaune foncé
                "in progress" => new SolidColorBrush((Color)ColorConverter.ConvertFromString("#D97706")),  // Jaune foncé
                "in-progress" => new SolidColorBrush((Color)ColorConverter.ConvertFromString("#D97706")),  // Jaune foncé
                "completed" => new SolidColorBrush((Color)ColorConverter.ConvertFromString("#16A34A")),  // Vert foncé
                "finished" => new SolidColorBrush((Color)ColorConverter.ConvertFromString("#16A34A")),  // Vert foncé
                "new" => new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2563EB")), // Bleu foncé
                _ => new SolidColorBrush((Color)ColorConverter.ConvertFromString("#64748B"))
            };
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class StatusBorderConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            return value?.ToString().ToLower() switch
            {
                "started" => new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FDE68A")),  // Jaune moyen
                "in progress" => new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FDE68A")),  // Jaune moyen
                "in-progress" => new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FDE68A")),  // Jaune moyen
                "completed" => new SolidColorBrush((Color)ColorConverter.ConvertFromString("#86EFAC")),  // Vert moyen
                "finished" => new SolidColorBrush((Color)ColorConverter.ConvertFromString("#86EFAC")),  // Vert moyen
                "new" => new SolidColorBrush((Color)ColorConverter.ConvertFromString("#BFDBFE")), // Bleu moyen
                _ => new SolidColorBrush(Colors.Transparent)
            };
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}