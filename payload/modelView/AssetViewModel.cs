using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using System.IO;
using System.Windows.Media.Imaging;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Front_essetrack.payload.modelView
{
    public class AssetViewModel
    {
        public int Id { get; set; } // Add this property
        public string? Facility { get; set; }
        public string? Surface { get; set; }
        public string? DH { get; set; }
        public string? EquipmentId { get; set; }
        public string? SerialNumber { get; set; }
        public string? CRN { get; set; }
        public string? NationalBoard { get; set; }
        public string? EquipmentDescription { get; set; }
        public string? EquipmentCategory { get; set; }
        public string? Manufacturer { get; set; }
        public string? DateBuilt { get; set; }
        public string? Manway { get; set; }
        public string? Status { get; set; }
        public string? Service { get; set; }
        public string? InspectionType { get; set; }
        public string? AssetType { get; set; }
        public DateOnly? last_inspection_date { get; set; }
        public DateOnly? next_inspection_date { get; set; }
        public string? ANumber { get; set; }
        public string? Client { get; set; }

        public string? Inspector { get; set; }  

        public ObservableCollection<AssetFileViewModel> AssetFiles { get; set; } = new ObservableCollection<AssetFileViewModel>();
        public ObservableCollection<CommentViewModel> Comments { get; set; } = new ObservableCollection<CommentViewModel>();

        // Propriété pour affichage nettoyé
        public string InspectionTypeDisplay
        {
            get
            {
                if (string.IsNullOrWhiteSpace(InspectionType))
                    return string.Empty;
                try
                {
                    // Si c'est un tableau JSON, on le parse
                    if (InspectionType.Trim().StartsWith("[") && InspectionType.Trim().EndsWith("]"))
                    {
                        var types = System.Text.Json.JsonSerializer.Deserialize<List<string>>(InspectionType);
                        return types != null ? string.Join(", ", types) : InspectionType;
                    }
                    // Sinon, on enlève les guillemets, crochets, barres obliques inverses et espaces inutiles
                    var cleaned = InspectionType.Replace("\\", "").Replace("\"", "").Replace("[", "").Replace("]", "");
                    // On retire tout caractère non lettre, virgule ou espace
                    cleaned = Regex.Replace(cleaned, "[^A-Za-z, ]", "");
                    // On retire les espaces multiples
                    cleaned = Regex.Replace(cleaned, @"\s+", " ").Trim();
                    return cleaned;
                }
                catch
                {
                    // Si erreur, retourne brut
                    return InspectionType;
                }
            }
        }
    }

    public class AssetFileViewModel : ICloneable
    {
        private string _type;
        private string _image;
        private BitmapImage _imageSource;

        public string Title { get; set; }
        
        public string Type
        {
            get => _type;
            set
            {
                _type = value;
                UpdateImageSource();
            }
        }

        public string Image
        {
            get => _image;
            set
            {
                _image = value;
                UpdateImageSource();
            }
        }

        public BitmapImage ImageSource
        {
            get => _imageSource;
            private set => _imageSource = value;
        }

        public bool IsImage => IsImageFile(Type);

        private void UpdateImageSource()
        {
            if (IsImage && !string.IsNullOrEmpty(Image) && File.Exists(Image))
            {
                try
                {
                    var bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.UriSource = new Uri(Image, UriKind.Absolute);
                    bitmap.EndInit();
                    bitmap.Freeze();
                    ImageSource = bitmap;
                }
                catch
                {
                    ImageSource = null;
                }
            }
            else
            {
                ImageSource = null;
            }
        }

        private bool IsImageFile(string type)
        {
            if (string.IsNullOrEmpty(type)) return false;
            return type.Equals("Image", StringComparison.OrdinalIgnoreCase);
        }

        public object Clone()
        {
            return new AssetFileViewModel
            {
                Title = this.Title,
                Type = this.Type,
                Image = this.Image
            };
        }
    }

    public class ReportViewModel
    {
        public string? Title { get; set; }
        public string? Type { get; set; }
        public string? Status { get; set; }
        public string? Job { get; set; }
        public string? AssignedJob { get; set; }
        public string? Inspector { get; set; }
        public string? Technical { get; set; }
        public string? Template { get; set; }
        public string? CadDesigner { get; set; }
        // New: Executive summary text for PDF export
        public string? ExecutiveSummary { get; set; }
        
        // Executive Summary individual text fields
        public string? VisualExternalSummary { get; set; }
        public string? NDESummary { get; set; }
        public string? VisualInternalSummary { get; set; }
    }

    public class CommentViewModel
    {
        public string? Title { get; set; }
        public string? Text { get; set; }
        public string? Author { get; set; }
        public DateTime Date { get; set; }
    }

}
