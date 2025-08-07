using System;
using System.Windows;
using System.Windows.Data;

namespace Front_essetrack.Converters
{
    public class TypeToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            if (value is string typeValue && parameter is string expectedType)
            {
                return typeValue?.Equals(expectedType, StringComparison.OrdinalIgnoreCase) == true 
                    ? Visibility.Visible 
                    : Visibility.Collapsed;
            }
            return Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
} 