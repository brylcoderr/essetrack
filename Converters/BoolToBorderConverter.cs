using System;
using System.Windows.Data;
using System.Windows.Media;
using System.Globalization;

namespace Front_essetrack.Converters
{
    public class BoolToBorderConverter : IValueConverter
    {
        private static readonly SolidColorBrush BorderBrush = new SolidColorBrush(Color.FromRgb(226, 232, 240));

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return BorderBrush;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
} 