using System.Collections.ObjectModel;
using System.ComponentModel;

namespace Front_essetrack.payload.modelView;

public class FlangeRateRowViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler PropertyChanged;

    private string _side;
    private string _service;
    private string _flangeRate;
    private string _temperature;
    private string _pressure;

    public string Side
    {
        get => _side;
        set
        {
            _side = value;
            OnPropertyChanged(nameof(Side));
        }
    }

    public string Service
    {
        get => _service;
        set
        {
            _service = value;
            OnPropertyChanged(nameof(Service));
        }
    }

    public string FlangeRate
    {
        get => _flangeRate;
        set
        {
            _flangeRate = value;
            OnPropertyChanged(nameof(FlangeRate));
        }
    }

    public string Temperature
    {
        get => _temperature;
        set
        {
            _temperature = value;
            OnPropertyChanged(nameof(Temperature));
        }
    }

    public string Pressure
    {
        get => _pressure;
        set
        {
            _pressure = value;
            OnPropertyChanged(nameof(Pressure));
        }
    }

    // Option lists for dropdowns
    public ObservableCollection<string> FlangeRateSideOptions { get; } = new ObservableCollection<string>
    {
        "Shell"
    };

    public ObservableCollection<string> ServiceOptions { get; } = new ObservableCollection<string>
    {
        "Sour Gas", "Sweet Gas", "Fuel Gas", "Oil", "Sour Oil", "Sweet Emulsion",
        "Sour Emulsion", "Lube Oil", "Propane", "Glycol", "Amine", "Heat Medium",
        "Produced Water", "LPG", "Lift Gas", "Air", "Steam"
    };

    public ObservableCollection<string> FlangeRateOptions { get; } = new ObservableCollection<string>
    {
        "150", "300", "400", "600", "900", "1500", "2500"
    };

    public ObservableCollection<string> TemperatureOptions { get; } = new ObservableCollection<string>
    {
        "100", "200", "300", "400", "500", "600", "650", "700", "750", "800", "850", "900", "950", "1000"
    };

    protected void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}