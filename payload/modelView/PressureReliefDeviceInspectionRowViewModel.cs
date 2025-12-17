using System.Collections.ObjectModel;
using System.ComponentModel;

namespace Front_essetrack.payload.modelView
{
    public class PressureReliefDeviceInspectionRowViewModel : INotifyPropertyChanged
    {
        private string _item = string.Empty;
        private string _condition = "N/A";
        private bool _ncr = false;
        private string _type = "N/A";

        // Item (editable)
        public string Item
        {
            get => _item;
            set
            {
                _item = value;
                OnPropertyChanged(nameof(Item));
            }
        }

        // Condition
        public string Condition
        {
            get => _condition;
            set
            {
                _condition = value;
                OnPropertyChanged(nameof(Condition));
            }
        }

        // NCR (checkbox)
        public bool NCR
        {
            get => _ncr;
            set
            {
                _ncr = value;
                OnPropertyChanged(nameof(NCR));
            }
        }

        // Type
        public string Type
        {
            get => _type;
            set
            {
                _type = value;
                OnPropertyChanged(nameof(Type));
            }
        }

        // Options for dropdowns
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

        // Static list of the 16 predefined inspection items
        public static readonly string[] PredefinedItems = new string[]
        {
            "PRD CRN is registered in the current Province",
            "PRD Set Pressure is equal or less than PE MAWP",
            "PRD Service seal is intact",
            "PRD Blow Down Seal is intact",
            "PRD Service Tag In Place",
            "PRD Lift Lever Tie Down Removed and Operable",
            "PRD Discharge piping Equal or Larger than Inlet piping",
            "All Isolation Blinds Removed",
            "Block Valves Car sealed Open",
            "PRD Installed in the Vertical Up Position",
            "Discharge Piping Clear",
            "Discharge Piping Supported",
            "Discharge Piping Drain Provided",
            "PSV Free of Leakage",
            "PSV free of External Damage",
            "Flange Studs fully Engaged"
        };

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}