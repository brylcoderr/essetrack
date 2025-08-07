using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace Front_essetrack.Converters
{
    public class BooleanToColorConverter : IValueConverter
    {
        public string OnlineColor { get; set; } = "#22C55E";
        public string OfflineColor { get; set; } = "#94A3B8";

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool isOnline)
            {
                return new SolidColorBrush((Color)ColorConverter.ConvertFromString(
                    isOnline ? OnlineColor : OfflineColor));
            }
            return new SolidColorBrush((Color)ColorConverter.ConvertFromString(OfflineColor));
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
} 