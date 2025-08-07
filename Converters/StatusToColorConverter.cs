using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace Front_essetrack.Converters
{
    public class StatusToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string status)
            {
                return status.ToLower() switch
                {
                    "in progress" => "#FEF9C3",  // Jaune clair pour "In Progress"
                    "finished" => "#DCFCE7",      // Vert clair pour "Finished"
                    _ => "#F1F5F9"               // Gris clair par défaut
                };
            }
            return "#F1F5F9";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
} 