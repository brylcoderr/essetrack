using System;
using System.Globalization;
using System.Windows.Data;

namespace Front_essetrack.Converters
{
    public class MultiplyConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null || parameter == null)
                return 0;

            if (double.TryParse(value.ToString(), out double width) && 
                double.TryParse(parameter.ToString(), out double multiplier))
            {
                return width * multiplier;
            }

            return 0;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
} 