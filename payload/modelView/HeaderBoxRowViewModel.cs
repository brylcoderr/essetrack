using System.Collections.ObjectModel;
using System.ComponentModel;

public class HeaderBoxRowViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler PropertyChanged;

    private string _component;
    private string _material;
    private string _nominal;
    private string _shortDiameter;
    private string _longDiameter;
    private string _unit;
    private string _comments;

    public string Component { 
        get => _component; 
        set { 
            _component = value; 
            OnPropertyChanged(nameof(Component)); 
        } 
    }
    
    public string Material { 
        get => _material; 
        set { 
            _material = value; 
            OnPropertyChanged(nameof(Material)); 
        } 
    }
    
    public string Nominal { 
        get => _nominal; 
        set { 
            _nominal = value; 
            OnPropertyChanged(nameof(Nominal)); 
        } 
    }
    
    public string ShortDiameter { 
        get => _shortDiameter; 
        set { 
            _shortDiameter = value; 
            OnPropertyChanged(nameof(ShortDiameter)); 
        } 
    }
    
    public string LongDiameter { 
        get => _longDiameter; 
        set { 
            _longDiameter = value; 
            OnPropertyChanged(nameof(LongDiameter)); 
        } 
    }
    
    public string Unit { 
        get => _unit; 
        set { 
            _unit = value; 
            OnPropertyChanged(nameof(Unit)); 
        } 
    }
    
    public string Comments { 
        get => _comments; 
        set { 
            _comments = value; 
            OnPropertyChanged(nameof(Comments)); 
        } 
    }
    
    // Option lists for dropdowns
    public ObservableCollection<string> HeaderBoxComponentsOptions { get; } = new ObservableCollection<string>
    {
        "Header Box", "Header Box 1", "Header Box 2", "Header Box 3"
    };
    
    public ObservableCollection<string> MaterialOptions { get; } = new ObservableCollection<string>
    {
        "SA106-B", "SA234 WPB", "SA283-C", "SA283D", "SA285-C", "SA333-6", 
        "SA36", "SA414-G", "SA515-70", "SA516-70", "SA53-B", "SA-283-B"
    };
    
    public ObservableCollection<string> UnitOptions { get; } = new ObservableCollection<string>
    {
        "inches", "milimeters"
    };
    
    protected void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}