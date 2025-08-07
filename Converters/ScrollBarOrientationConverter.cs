using System;
using System.Globalization;
using System.Windows.Controls;
using System.Windows.Data;

namespace Front_essetrack.Converters
{
    public class ScrollBarOrientationConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is Orientation orientation)
            {
                return orientation == Orientation.Horizontal ? false : true;
            }
            return false;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
} 