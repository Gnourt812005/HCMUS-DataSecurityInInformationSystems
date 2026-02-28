using CommunityToolkit.Mvvm.ComponentModel;

namespace oracle_access_control.Models
{
    public partial class TableColumn : ObservableObject
    {
        private string _name = string.Empty;
        private string _dataType = string.Empty;
        private bool _nullable;

        public string Name
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }

        public string DataType
        {
            get => _dataType;
            set => SetProperty(ref _dataType, value);
        }

        public bool Nullable
        {
            get => _nullable;
            set => SetProperty(ref _nullable, value);
        }
    }
}
