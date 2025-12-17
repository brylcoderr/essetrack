using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Front_essetrack.Models
{
    public class BaseRow : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        public virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class LocationRow : BaseRow
    {
        private string _location;
        public string Location
        {
            get => _location;
            set
            {
                _location = value;
                OnPropertyChanged();
            }
        }
    }

    public class StaticDataRow : BaseRow
    {
        private string _staticData;
        public string StaticData
        {
            get => _staticData;
            set
            {
                _staticData = value;
                OnPropertyChanged();
            }
        }
    }

    public class DesignInfoRow : BaseRow
    {
        private string _designInfo;
        public string DesignInfo
        {
            get => _designInfo;
            set
            {
                _designInfo = value;
                OnPropertyChanged();
            }
        }

        private string _side;
        public string Side
        {
            get => _side;
            set
            {
                _side = value;
                OnPropertyChanged();
            }
        }

        private string _service;
        public string Service
        {
            get => _service;
            set
            {
                _service = value;
                OnPropertyChanged();
            }
        }

        private string _pressureValue;
        public string PressureValue
        {
            get => _pressureValue;
            set
            {
                _pressureValue = value;
                OnPropertyChanged();
            }
        }

        private string _pressureUnit;
        public string PressureUnit
        {
            get => _pressureUnit;
            set
            {
                _pressureUnit = value;
                OnPropertyChanged();
            }
        }

        private string _tempValue;
        public string TempValue
        {
            get => _tempValue;
            set
            {
                _tempValue = value;
                OnPropertyChanged();
            }
        }

        private string _tempUnit;
        public string TempUnit
        {
            get => _tempUnit;
            set
            {
                _tempUnit = value;
                OnPropertyChanged();
            }
        }

        private string _mdmt;
        public string MDMT
        {
            get => _mdmt;
            set
            {
                _mdmt = value;
                OnPropertyChanged();
            }
        }

        private string _unit;
        public string Unit
        {
            get => _unit;
            set
            {
                _unit = value;
                OnPropertyChanged();
            }
        }

        private string _efficiency;
        public string Efficiency
        {
            get => _efficiency;
            set
            {
                _efficiency = value;
                OnPropertyChanged();
            }
        }

        private string _corrosionAllowance;
        public string CorrosionAllowance
        {
            get => _corrosionAllowance;
            set
            {
                _corrosionAllowance = value;
                OnPropertyChanged();
            }
        }

        private string _pwht;
        public string PWHT
        {
            get => _pwht;
            set
            {
                _pwht = value;
                OnPropertyChanged();
            }
        }
    }

    public class ComponentRow : BaseRow
    {
        private string _component;
        public string Component
        {
            get => _component;
            set
            {
                _component = value;
                OnPropertyChanged();
            }
        }
    }

    public class PRDRow : BaseRow
    {
        private string _prd;
        public string PRD
        {
            get => _prd;
            set
            {
                _prd = value;
                OnPropertyChanged();
            }
        }
    }

    public class PRDInspectionRow : BaseRow
    {
        private string _inspection;
        public string Inspection
        {
            get => _inspection;
            set
            {
                _inspection = value;
                OnPropertyChanged();
            }
        }
    }

    public class PRDObservationRow : BaseRow
    {
        private string _observation;
        public string Observation
        {
            get => _observation;
            set
            {
                _observation = value;
                OnPropertyChanged();
            }
        }
    }

    public class PRDRecommendationRow : BaseRow
    {
        private string _recommendation;
        public string Recommendation
        {
            get => _recommendation;
            set
            {
                _recommendation = value;
                OnPropertyChanged();
            }
        }
    }

    public class VERow : BaseRow
    {
        private string _ve;
        public string VE
        {
            get => _ve;
            set
            {
                _ve = value;
                OnPropertyChanged();
            }
        }
    }

    public class ExternalObservationRow : BaseRow
    {
        private string _observation;
        public string Observation
        {
            get => _observation;
            set
            {
                _observation = value;
                OnPropertyChanged();
            }
        }
    }

    public class ExternalRecommendationRow : BaseRow
    {
        private string _recommendation;
        public string Recommendation
        {
            get => _recommendation;
            set
            {
                _recommendation = value;
                OnPropertyChanged();
            }
        }
    }

    public class YearsInfoRow : BaseRow
    {
        private string _yearsInfo;
        public string YearsInfo
        {
            get => _yearsInfo;
            set
            {
                _yearsInfo = value;
                OnPropertyChanged();
            }
        }
    }

    public class FitnessForServiceRow : BaseRow
    {
        private string _fitnessForService;
        public string FitnessForService
        {
            get => _fitnessForService;
            set
            {
                _fitnessForService = value;
                OnPropertyChanged();
            }
        }
    }

    public class HeaderBoxRow : BaseRow
    {
        private string _components;
        public string Components
        {
            get => _components;
            set
            {
                _components = value;
                OnPropertyChanged();
            }
        }

        private string _type;
        public string Type
        {
            get => _type;
            set
            {
                _type = value;
                OnPropertyChanged();
            }
        }

        private string _material;
        public string Material
        {
            get => _material;
            set
            {
                _material = value;
                OnPropertyChanged();
            }
        }

        private string _diameterType;
        public string DiameterType
        {
            get => _diameterType;
            set
            {
                _diameterType = value;
                OnPropertyChanged();
            }
        }

        private string _nominal;
        public string Nominal
        {
            get => _nominal;
            set
            {
                _nominal = value;
                OnPropertyChanged();
            }
        }

        private string _shortDiameter;
        public string ShortDiameter
        {
            get => _shortDiameter;
            set
            {
                _shortDiameter = value;
                OnPropertyChanged();
            }
        }

        private string _longDiameter;
        public string LongDiameter
        {
            get => _longDiameter;
            set
            {
                _longDiameter = value;
                OnPropertyChanged();
            }
        }

        private string _unit;
        public string Unit
        {
            get => _unit;
            set
            {
                _unit = value;
                OnPropertyChanged();
            }
        }

        private string _comments;
        public string Comments
        {
            get => _comments;
            set
            {
                _comments = value;
                OnPropertyChanged();
            }
        }

        private string _action;
        public string Action
        {
            get => _action;
            set
            {
                _action = value;
                OnPropertyChanged();
            }
        }
    }

    public class PictureRow : BaseRow
    {
        private string _picture;
        private string _title;
        private string _description;
        private string _imagePath;

        public string Picture
        {
            get => _picture;
            set
            {
                _picture = value;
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

        public string Description
        {
            get => _description;
            set
            {
                _description = value;
                OnPropertyChanged();
            }
        }

        public string ImagePath
        {
            get => _imagePath;
            set
            {
                _imagePath = value;
                OnPropertyChanged();
            }
        }
    }

    public class CMLRow : BaseRow
    {
        private string _cml;
        public string CML
        {
            get => _cml;
            set
            {
                _cml = value;
                OnPropertyChanged();
            }
        }
    }

    public class PipingCMLRow : BaseRow
    {
        private string _pipingCML;
        public string PipingCML
        {
            get => _pipingCML;
            set
            {
                _pipingCML = value;
                OnPropertyChanged();
            }
        }
    }

    public class NozzlesCMLRow : BaseRow
    {
        private string _nozzlesCML;
        public string NozzlesCML
        {
            get => _nozzlesCML;
            set
            {
                _nozzlesCML = value;
                OnPropertyChanged();
            }
        }
    }

    public class FlangeRateRow : BaseRow
    {
        private string _flangeRate;
        public string FlangeRate
        {
            get => _flangeRate;
            set
            {
                _flangeRate = value;
                OnPropertyChanged();
            }
        }
    }

    public class HeaderBoxCMLRow : BaseRow
    {
        private string _headerBoxCML;
        public string HeaderBoxCML
        {
            get => _headerBoxCML;
            set
            {
                _headerBoxCML = value;
                OnPropertyChanged();
            }
        }
    }

    public class BlockRow : BaseRow
    {
        private string _block;
        public string Block
        {
            get => _block;
            set
            {
                _block = value;
                OnPropertyChanged();
            }
        }
    }

    public class CommentRow : BaseRow
    {
        private string _comment;
        public string Comment
        {
            get => _comment;
            set
            {
                _comment = value;
                OnPropertyChanged();
            }
        }
    }

    public class DrawingRow : BaseRow
    {
        private string _drawing;
        private string _description;
        private string _imagePath;

        public string Drawing
        {
            get => _drawing;
            set
            {
                _drawing = value;
                OnPropertyChanged();
            }
        }

        public string Description
        {
            get => _description;
            set
            {
                _description = value;
                OnPropertyChanged();
            }
        }

        public string ImagePath
        {
            get => _imagePath;
            set
            {
                _imagePath = value;
                OnPropertyChanged();
            }
        }
    }

    public class VesselCMLRow : BaseRow
    {
        private string _vesselCML;
        public string VesselCML
        {
            get => _vesselCML;
            set
            {
                _vesselCML = value;
                OnPropertyChanged();
            }
        }
    }

    public class VEInspectionRow : BaseRow
    {
        private string _item;
        private string _condition;
        private string _comments;
        private string _type;
        private bool _actionItemMaintenance;
        private bool _ncr;

        public string Item
        {
            get => _item;
            set
            {
                _item = value;
                OnPropertyChanged();
            }
        }

        public string Condition
        {
            get => _condition;
            set
            {
                _condition = value;
                OnPropertyChanged();
            }
        }

        public string Comments
        {
            get => _comments;
            set
            {
                _comments = value;
                OnPropertyChanged();
            }
        }

        public string Type
        {
            get => _type;
            set
            {
                _type = value;
                OnPropertyChanged();
            }
        }

        public bool ActionItemMaintenance
        {
            get => _actionItemMaintenance;
            set
            {
                _actionItemMaintenance = value;
                OnPropertyChanged();
            }
        }

        public bool NCR
        {
            get => _ncr;
            set
            {
                _ncr = value;
                OnPropertyChanged();
            }
        }
    }
} 