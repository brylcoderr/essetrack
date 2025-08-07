using Front_essetrack.Models;
using Front_essetrack.payload.api;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;

namespace Front_essetrack.payload.modelView
{
    public class NcrViewModel : INotifyPropertyChanged
    {
        private ObservableCollection<Ncr> _items;
        public ObservableCollection<Ncr> Items
        {
            get { return _items; }
            set { _items = value; OnPropertyChanged(nameof(Items)); }
        }

        private int _currentPage;
        public int CurrentPage
        {
            get { return _currentPage; }
            set { _currentPage = value; OnPropertyChanged(nameof(CurrentPage)); }
        }

        private int _lastPage;
        public int LastPage
        {
            get { return _lastPage; }
            set { _lastPage = value; OnPropertyChanged(nameof(LastPage)); }
        }

        private int _total;
        public int Total
        {
            get { return _total; }
            set { _total = value; OnPropertyChanged(nameof(Total)); }
        }

        private int _from;
        public int From
        {
            get { return _from; }
            set { _from = value; OnPropertyChanged(nameof(From)); }
        }

        private int _to;
        public int To
        {
            get { return _to; }
            set { _to = value; OnPropertyChanged(nameof(To)); }
        }

        private string _searchText;
        public string SearchText
        {
            get { return _searchText; }
            set { _searchText = value; OnPropertyChanged(nameof(SearchText)); }
        }

        private string _selectedStatus = "all";
        public string SelectedStatus
        {
            get { return _selectedStatus; }
            set { _selectedStatus = value; OnPropertyChanged(nameof(SelectedStatus)); }
        }

        private ObservableCollection<ModernPaginationNumber> _paginationNumbers;
        public ObservableCollection<ModernPaginationNumber> PaginationNumbers
        {
            get { return _paginationNumbers; }
            set { _paginationNumbers = value; OnPropertyChanged(nameof(PaginationNumbers)); }
        }
        
        public List<string> StatusOptions { get; } = new List<string> { "all", "pending", "open", "closed" };

        public NcrViewModel()
        {
            Items = new ObservableCollection<Ncr>();
            PaginationNumbers = new ObservableCollection<ModernPaginationNumber>();
        }

        public void UpdateData(NcrApiResponse apiResponse)
        {
           /* var data = apiResponse.Data;
            Items = new ObservableCollection<Ncr>(data.Data);
            CurrentPage = data.CurrentPage;
            LastPage = data.LastPage;
            Total = data.Total;
            From = data.From;
            To = data.To;*/
            SetPagination();
        }

        private void SetPagination()
        {
            PaginationNumbers.Clear();
            int startPage = Math.Max(1, CurrentPage - 2);
            int endPage = Math.Min(LastPage, CurrentPage + 2);

            if (CurrentPage > 1)
            {
                PaginationNumbers.Add(new ModernPaginationNumber { Page = CurrentPage - 1, DisplayText = " < " });
            }

            if (startPage > 1)
            {
                PaginationNumbers.Add(new ModernPaginationNumber { Page = 1, DisplayText = "1" });
                if (startPage > 2)
                {
                    PaginationNumbers.Add(new ModernPaginationNumber { IsSeparator = true });
                }
            }

            for (int i = startPage; i <= endPage; i++)
            {
                PaginationNumbers.Add(new ModernPaginationNumber { Page = i, DisplayText = i.ToString(), IsCurrent = i == CurrentPage });
            }

            if (endPage < LastPage)
            {
                if (endPage < LastPage - 1)
                {
                    PaginationNumbers.Add(new ModernPaginationNumber { IsSeparator = true });
                }
                PaginationNumbers.Add(new ModernPaginationNumber { Page = LastPage, DisplayText = LastPage.ToString() });
            }

            if (CurrentPage < LastPage)
            {
                PaginationNumbers.Add(new ModernPaginationNumber { Page = CurrentPage + 1, DisplayText = " > " });
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
} 