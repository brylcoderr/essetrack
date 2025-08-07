using Front_essetrack.Models;
using System.Windows;
using System.Windows.Controls;

namespace Front_essetrack.Views
{
    public class PaginationTemplateSelector : DataTemplateSelector
    {
        public DataTemplate PageNumberTemplate { get; set; }
        public DataTemplate SeparatorTemplate { get; set; }

        public override DataTemplate SelectTemplate(object item, DependencyObject container)
        {
            if (item is PaginationNumber paginationNumber)
            {
                if (paginationNumber.Number == -1)
                {
                    return SeparatorTemplate;
                }
                return PageNumberTemplate;
            }
            return base.SelectTemplate(item, container);
        }
    }
} 