using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace Front_essetrack.Converters
{
    public class ColorNameToBrushConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string name)
            {
                switch (name.Trim().ToLower())
                {
                    case "white": return Brushes.White;
                    case "green": return (Brush)new BrushConverter().ConvertFromString("#4CAF50")!; // Material green
                    case "yellow": return (Brush)new BrushConverter().ConvertFromString("#FFC107")!; // Amber
                    case "blue": return (Brush)new BrushConverter().ConvertFromString("#2196F3")!; // Material blue
                }
            }
            return Brushes.Transparent;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}