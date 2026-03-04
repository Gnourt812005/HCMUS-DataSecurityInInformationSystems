using CommunityToolkit.Mvvm.ComponentModel;

namespace oracle_winform.Types
{
    public partial class PrivilegeItem : ObservableObject
    {
        private string _name = string.Empty;
        private bool _isChecked;
        private bool _supportsColumnLevel;
        List<string> _grantedColumns = new List<string>();

        public string Name
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }

        public bool IsChecked
        {
            get => _isChecked;
            set => SetProperty(ref _isChecked, value);
        }

        public bool SupportsColumnLevel
        {
            get => _supportsColumnLevel;
            set => SetProperty(ref _supportsColumnLevel, value);
        }

        public List<string> GrantedColumns
        {
            get => _grantedColumns;
            set => SetProperty(ref _grantedColumns, value);
        }
    }
}
