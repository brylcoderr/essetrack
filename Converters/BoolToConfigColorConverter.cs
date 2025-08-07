using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace Front_essetrack.Converters
{
    public class BoolToConfigColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool b)
                return b ? (SolidColorBrush)(new BrushConverter().ConvertFrom("#666")) : (SolidColorBrush)(new BrushConverter().ConvertFrom("#ccc"));
            return (SolidColorBrush)(new BrushConverter().ConvertFrom("#ccc"));
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
} 