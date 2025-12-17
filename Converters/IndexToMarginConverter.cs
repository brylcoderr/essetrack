using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Front_essetrack.Converters
{
    public class IndexToMarginConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null)
                return new Thickness(0);
            if (!int.TryParse(value.ToString(), out int index))
                return new Thickness(0);
            return index == 0 ? new Thickness(0) : new Thickness(16, 0, 0, 0);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
} 