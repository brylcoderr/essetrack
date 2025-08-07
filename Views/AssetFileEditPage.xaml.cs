using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
using Front_essetrack.payload.modelView;
using System.IO;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Linq;

namespace Front_essetrack.Views
{
    public partial class AssetFileEditPage : Page, INotifyPropertyChanged
    {
        private string _asset;
        private string _title;
        private string _type;
        private string _image;
        private List<string> _fileTypes;
        private readonly string _originalAsset;
        private readonly AssetViewModel _assetViewModel;
        private readonly AssetFileViewModel _editingFile;
        private readonly int _fileIndex;
        private string _selectedFilePath;
        private readonly string _assetsDirectory;
        private readonly string[] _imageExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".bmp" };
        private string _imageFileName;
        private readonly AssignedJobViewModel _fromAssignedJob;

        public event PropertyChangedEventHandler PropertyChanged;

        public string Asset
        {
            get => _asset;
            set
            {
                _asset = value;
                OnPropertyChanged();
            }
        }

        public string Title
        {
            get => _title;
            set
            {
                _title = value;
                OnPropertyChanged();
            }
        }

        public string Type
        {
            get => _type;
            set
            {
                if (_type != value)
                {
                    _type = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(IsImage));
                    UpdateImageSource();
                }
            }
        }

        public string Image
        {
            get => _image;
            set
            {
                if (_image != value)
                {
                    _image = value;
                    ImageFileName = string.IsNullOrEmpty(_image) ? null : Path.GetFileName(_image);
                    OnPropertyChanged();
                    UpdateImageSource();
                }
            }
        }

        public List<string> FileTypes
        {
            get => _fileTypes;
            set
            {
                _fileTypes = value;
                OnPropertyChanged();
            }
        }

        public bool IsImage => Type?.Equals("Image", StringComparison.OrdinalIgnoreCase) ?? false;

        private BitmapImage _imageSource;
        public BitmapImage ImageSource
        {
            get => _imageSource;
            private set
            {
                _imageSource = value;
                OnPropertyChanged();
            }
        }

        public RelayCommand ChooseFileCommand { get; private set; }
        public RelayCommand UpdateCommand { get; private set; }
        public RelayCommand UpdateAndContinueCommand { get; private set; }
        public RelayCommand CancelCommand { get; private set; }
        public RelayCommand ClearImageCommand { get; private set; }

        public string PageTitle { get; private set; }
        public string BreadcrumbAssetDetails { get; private set; }
        public string ImageFileName
        {
            get => _imageFileName;
            set
            {
                _imageFileName = value;
                OnPropertyChanged();
            }
        }

        public AssetFileEditPage(AssetViewModel asset, AssetFileViewModel file = null, int fileIndex = -1, AssignedJobViewModel fromAssignedJob = null)
        {
            InitializeComponent();
            DataContext = this;

            _assetViewModel = asset;
            _fileIndex = fileIndex;
            _assetsDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets");
            _fromAssignedJob = fromAssignedJob;

            if (!Directory.Exists(_assetsDirectory))
            {
                Directory.CreateDirectory(_assetsDirectory);
            }
            
            Asset = asset.EquipmentId;
            FileTypes = new List<string> { "Image", "File" };
            BreadcrumbAssetDetails = $"Asset Details: {asset.EquipmentId}";

            if (file != null)
            {
                _editingFile = file.Clone() as AssetFileViewModel;
                PageTitle = "Update Image & File";
                LoadExistingFile(file);
            }
            else
            {
                _editingFile = new AssetFileViewModel();
                PageTitle = "Add Image & File";
                Title = asset.EquipmentId; // Default title for new file
            }

            InitializeCommands();
        }

        private void InitializeCommands()
        {
            ChooseFileCommand = new RelayCommand(_ => ChooseFile());
            UpdateCommand = new RelayCommand(_ => Update());
            UpdateAndContinueCommand = new RelayCommand(_ => UpdateAndContinue());
            CancelCommand = new RelayCommand(_ => Cancel());
            ClearImageCommand = new RelayCommand(_ => ClearImage());
        }

        private void LoadExistingFile(AssetFileViewModel file)
        {
            Title = file.Title;
            Image = file.Image; // This will just be the filename
            _selectedFilePath = file.Image;

            // Determine the Type based on the file extension
            string extension = Path.GetExtension(file.Image ?? "");
            Type = _imageExtensions.Contains(extension, StringComparer.OrdinalIgnoreCase) ? "Image" : "File";
            // UpdateImageSource is called automatically when Image or Type properties are set.
        }

        private void UpdateImageSource()
        {
            ImageSource = null;
            if (Type == "Image" && !string.IsNullOrEmpty(Image))
            {
                string fileName = Path.GetFileName(Image);
                string absolutePath = Path.Combine(_assetsDirectory, fileName);

                if (File.Exists(absolutePath))
                {
                    try
                    {
                        // More robust image loading via MemoryStream to avoid file locks and caching issues
                        byte[] imageData = File.ReadAllBytes(absolutePath);
                        var bitmap = new BitmapImage();
                        
                        using (var stream = new MemoryStream(imageData))
                        {
                            bitmap.BeginInit();
                            bitmap.CacheOption = BitmapCacheOption.OnLoad;
                            bitmap.StreamSource = stream;
                            bitmap.EndInit();
                        }

                        bitmap.Freeze(); // Freeze for performance and thread-safety
                        ImageSource = bitmap;
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Error loading image from stream: {ex.Message}");
                        ImageSource = null;
                    }
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine($"Image file not found at: {absolutePath}");
                    ImageSource = null;
                }
            }
        }

        private void ChooseFile()
        {
            var openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = Type == "Image"
                ? "Image files (*.png;*.jpeg;*.jpg;*.gif;*.bmp)|*.png;*.jpeg;*.jpg;*.gif;*.bmp|All files (*.*)|*.*"
                : "All files (*.*)|*.*";

            if (openFileDialog.ShowDialog() == true)
            {
                string sourceFilePath = openFileDialog.FileName;
                string fileName = Path.GetFileName(sourceFilePath);
                string uniqueFileName = $"{Guid.NewGuid()}_{fileName}";
                string destinationPath = Path.Combine(_assetsDirectory, uniqueFileName);

                try
                {
                    Directory.CreateDirectory(_assetsDirectory);
                    File.Copy(sourceFilePath, destinationPath, true);

                    if (string.IsNullOrWhiteSpace(Title) || Title == _assetViewModel.EquipmentId)
                    {
                        Title = Path.GetFileNameWithoutExtension(sourceFilePath);
                    }

                    // IMPORTANT: Store only the unique filename
                    Image = uniqueFileName;
                    _selectedFilePath = uniqueFileName;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error copying file: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private bool SaveEdits()
        {
            if (string.IsNullOrWhiteSpace(Title))
            {
                MessageBox.Show("Please enter a title.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(Type))
            {
                MessageBox.Show("Please select a type.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            _editingFile.Title = Title;
            _editingFile.Type = Path.GetExtension(Image)?.TrimStart('.') ?? "file"; // Save extension as Type
            _editingFile.Image = Path.GetFileName(Image); // Ensure only filename is saved

            if (_fileIndex >= 0 && _assetViewModel.AssetFiles != null && _fileIndex < _assetViewModel.AssetFiles.Count)
            {
                _assetViewModel.AssetFiles[_fileIndex] = _editingFile.Clone() as AssetFileViewModel;
            }
            else if (_assetViewModel.AssetFiles != null)
            {
                _assetViewModel.AssetFiles.Add(_editingFile.Clone() as AssetFileViewModel);
            }

            return true;
        }

        private void Update()
        {
            if (SaveEdits())
            {
                if (_fromAssignedJob != null)
                {
                    NavigationService.Navigate(new AssignedJobDetailsPage(_fromAssignedJob));
                }
                else if (NavigationService.CanGoBack)
                {
                    NavigationService.GoBack();
                }
            }
        }

        private void UpdateAndContinue()
        {
            if(SaveEdits())
            {
                MessageBox.Show("Changes saved successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void Cancel()
        {
            if (_fromAssignedJob != null)
            {
                NavigationService.Navigate(new AssignedJobDetailsPage(_fromAssignedJob));
            }
            else if (NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
        }

        private void ClearImage()
        {
            Image = null;
            _selectedFilePath = null;
        }

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private void GoBack_Click(object sender, MouseButtonEventArgs e)
        {
            if (_fromAssignedJob != null)
            {
                NavigationService.Navigate(new AssignedJobDetailsPage(_fromAssignedJob));
            }
            else if (NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
        }

        private void GoToAssetsPage_Click(object sender, MouseButtonEventArgs e)
        {
            this.NavigationService.Navigate(new AssetsPage());
        }
    }

    public class RelayCommand : ICommand
    {
        private readonly Action<object> _execute;
        private readonly Func<object, bool> _canExecute;

        public event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        public RelayCommand(Action<object> execute, Func<object, bool> canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        public bool CanExecute(object parameter)
        {
            return _canExecute == null || _canExecute(parameter);
        }

        public void Execute(object parameter)
        {
            _execute(parameter);
        }
    }
} 