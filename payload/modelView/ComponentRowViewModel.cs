using System.Collections.ObjectModel;
using System.ComponentModel;

public class ComponentRowViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    private string _component = string.Empty;
    private string _type = string.Empty;
    private string _material = string.Empty;
    private string _nominal = string.Empty;
    private string _diameterValue = string.Empty;
    private string _diameterType = string.Empty;
    private string _comments = string.Empty;

    public string Component {
        get => _component;
        set {
            _component = value;
            OnPropertyChanged(nameof(Component));
        }
    }

    public string Type {
        get => _type;
        set {
            _type = value;
            OnPropertyChanged(nameof(Type));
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

    public string DiameterValue {
        get => _diameterValue;
        set {
            _diameterValue = value;
            OnPropertyChanged(nameof(DiameterValue));
        }
    }

    public string DiameterType {
        get => _diameterType;
        set {
            _diameterType = value;
            OnPropertyChanged(nameof(DiameterType));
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
    public ObservableCollection<string> ComponentsOptions { get; } = new ObservableCollection<string>
    {
        "Shell", "Head", "Header Box", "Shell 1", "Shell 2", "Shell 3",
        "Head 1", "Head 2", "Head 3", "Header Box 1", "Header Box 2", "Header Box 3"
    };

    public ObservableCollection<string> TypeOptions { get; } = new ObservableCollection<string>
    {
        "Pipe", "Plate", "Ellipsoidal", "Hemispherical", "Flat", "Torispherical"
    };

    public ObservableCollection<string> MaterialOptions { get; } = new ObservableCollection<string>
    {
        "SA106-B", "SA234 WPB", "SA283-C", "SA283D", "SA285-C", "SA333-6",
        "SA36", "SA414-G", "SA515-70", "SA516-70", "SA53-B", "SA-283-B"
    };

    public ObservableCollection<string> DiameterTypeOptions { get; } = new ObservableCollection<string>
    {
        "outside", "inside"
    };

    protected void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}