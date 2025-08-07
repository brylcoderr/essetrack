using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Front_essetrack.Converters
{
    public class NonZeroToVisibleConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is int count)
            {
                // Si la collection n'est pas vide (count > 0), on affiche l'élément
                return count > 0 ? Visibility.Visible : Visibility.Collapsed;
            }

            // Par défaut, on cache l'élément
            return Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
} 