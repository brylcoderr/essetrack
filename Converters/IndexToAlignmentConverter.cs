using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Front_essetrack.Converters
{
    public class IndexToAlignmentConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null)
                return System.Windows.HorizontalAlignment.Center;
            if (!int.TryParse(value.ToString(), out int index))
                return System.Windows.HorizontalAlignment.Center;
            return index == 0 ? System.Windows.HorizontalAlignment.Center : System.Windows.HorizontalAlignment.Left;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
} 