using System;
using System.Globalization;
using System.Windows.Data;

namespace Front_essetrack.Converters
{
    public class PercentToWidthConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            double percent = value is double d ? d : 0;
            double maxWidth = parameter != null ? System.Convert.ToDouble(parameter) : 200;
            return percent * maxWidth;
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
} 