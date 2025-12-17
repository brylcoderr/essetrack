using System.Collections.ObjectModel;
using System.ComponentModel;

public class VIInspectionRowViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler PropertyChanged;

    private string _item;
    private string _condition;
    private string _comments;
    private bool _ncr;
    private string _type;

    public string Item { 
        get => _item; 
        set { 
            _item = value; 
            OnPropertyChanged(nameof(Item)); 
        } 
    }
    
    public string Condition { 
        get => _condition; 
        set { 
            _condition = value; 
            OnPropertyChanged(nameof(Condition)); 
        } 
    }
    
    public string Comments { 
        get => _comments; 
        set { 
            _comments = value; 
            OnPropertyChanged(nameof(Comments)); 
        } 
    }
    
    public bool NCR { 
        get => _ncr; 
        set { 
            _ncr = value; 
            OnPropertyChanged(nameof(NCR)); 
        } 
    }
    
    public string Type { 
        get => _type; 
        set { 
            _type = value; 
            OnPropertyChanged(nameof(Type)); 
        } 
    }
    
    // Option lists for dropdowns
    public ObservableCollection<string> ConditionOptions { get; } = new ObservableCollection<string>
    {
        "N/A", "Accept", "Reject", "Observation"
    };
    
    public ObservableCollection<string> TypeOptions { get; } = new ObservableCollection<string>
    {
        "N/A", 
        "NCR Admin / Regulatory", 
        "NCR Operational", 
        "Needs Repair", 
        "Needs Operational / Maintenance", 
        "Needs Deferred Repair"
    };
    
    protected void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}