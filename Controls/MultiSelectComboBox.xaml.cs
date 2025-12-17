using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;

namespace Front_essetrack.Controls
{
    public partial class MultiSelectComboBox : UserControl, INotifyPropertyChanged
    {
        private ObservableCollection<MultiSelectItem> _items;
        private string _displayText;
        private bool _isDropDownOpen;
        private const int MaxTagsToShow = 3; // nombre de tags visibles avant overflow

        public event PropertyChangedEventHandler PropertyChanged;

        public ObservableCollection<MultiSelectItem> Items
        {
            get => _items;
            set
            {
                _items = value;
                OnPropertyChanged(nameof(Items));
            }
        }

        public string DisplayText
        {
            get => _displayText;
            set
            {
                _displayText = value;
                OnPropertyChanged(nameof(DisplayText));
            }
        }

        public bool IsDropDownOpen
        {
            get => _isDropDownOpen;
            set
            {
                _isDropDownOpen = value;
                OnPropertyChanged(nameof(IsDropDownOpen));
            }
        }

        public List<string> SelectedItems
        {
            get => Items?.Where(item => item.IsSelected).Select(item => item.Text).ToList() ?? new List<string>();
        }

        public MultiSelectComboBox()
        {
            InitializeComponent();
            this.DataContext = this;
            Items = new ObservableCollection<MultiSelectItem>();
            UpdateDisplayText();
        }

        private void MainComboBox_DropDownOpened(object sender, EventArgs e)
        {
            IsDropDownOpen = true;
            PopulateItems();
        }

        private void MainComboBox_DropDownClosed(object sender, EventArgs e)
        {
            IsDropDownOpen = false;
        }

        private void PopulateItems()
        {
            try
            {
                MainComboBox.Items.Clear();
                
                // Ajouter l'option "Tous"
                var allItem = new ComboBoxItem
                {
                    Content = "—",
                    Tag = "all"
                };
                allItem.Selected += AllItem_Selected;
                MainComboBox.Items.Add(allItem);

                // Ajouter les éléments avec checkboxes
                if (Items != null)
                {
                    foreach (var item in Items)
                    {
                        // Create a fresh checkbox for each item - DO NOT REUSE
                        var checkBox = new CheckBox
                        {
                            Content = item.Text,
                            IsChecked = item.IsSelected,
                            Margin = new Thickness(8, 4, 8, 4)
                        };
                        
                        // Create event handlers that properly capture the item
                        var currentItem = item;
                        checkBox.Checked += (s, e) => Item_Checked(currentItem, true);
                        checkBox.Unchecked += (s, e) => Item_Checked(currentItem, false);

                        var comboBoxItem = new ComboBoxItem
                        {
                            Content = checkBox,
                            Tag = item
                        };
                        MainComboBox.Items.Add(comboBoxItem);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in PopulateItems: {ex.Message}");
            }
        }

        private void AllItem_Selected(object sender, RoutedEventArgs e)
        {
            // Désélectionner tous les éléments
            foreach (var item in Items)
            {
                item.IsSelected = false;
            }
            UpdateDisplayText();
            MainComboBox.IsDropDownOpen = false;
        }

        private void Item_Checked(MultiSelectItem item, bool isChecked)
        {
            item.IsSelected = isChecked;
            UpdateDisplayText();
        }

        private void UpdateDisplayText()
        {
            OnPropertyChanged(nameof(TagDisplays));
        }

        public void SetItems(IEnumerable<string> items)
        {
            Items.Clear();
            foreach (var item in items)
            {
                Items.Add(new MultiSelectItem { Text = item, IsSelected = false });
            }
            UpdateDisplayText();
        }

        public void ClearSelection()
        {
            foreach (var item in Items)
            {
                item.IsSelected = false;
            }
            UpdateDisplayText();
        }

        // Pour le binding dans le template
        public IEnumerable<TagDisplay> TagDisplays
        {
            get
            {
                var selected = SelectedItems;
                for (int i = 0; i < Math.Min(selected.Count, MaxTagsToShow); i++)
                {
                    yield return new TagDisplay { Text = selected[i], RemoveCommand = new RelayCommand(() => RemoveTag(selected[i])) };
                }
                if (selected.Count > MaxTagsToShow)
                {
                    yield return new TagDisplay { Text = $"+{selected.Count - MaxTagsToShow}", IsOverflow = true };
                }
            }
        }

        private void RemoveTag(string tag)
        {
            var item = Items.FirstOrDefault(i => i.Text == tag);
            if (item != null)
            {
                item.IsSelected = false;
                UpdateDisplayText();
            }
        }

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class MultiSelectItem : INotifyPropertyChanged
    {
        private string _text;
        private bool _isSelected;

        public string Text
        {
            get => _text;
            set
            {
                _text = value;
                OnPropertyChanged(nameof(Text));
            }
        }

        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                _isSelected = value;
                OnPropertyChanged(nameof(IsSelected));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class TagDisplay
    {
        public string Text { get; set; }
        public bool IsOverflow { get; set; }
        public ICommand RemoveCommand { get; set; }
    }

    public class RelayCommand : ICommand
    {
        private readonly Action _execute;
        public RelayCommand(Action execute) => _execute = execute;
        public bool CanExecute(object parameter) => true;
        public void Execute(object parameter) => _execute();
        public event EventHandler CanExecuteChanged { add { } remove { } }
    }
} 