using CommunityToolkit.Mvvm.ComponentModel;

namespace oracle_winform.Models
{
    public partial class ColumnItem : ObservableObject
    {
        private string _name = string.Empty;
        private bool _isChecked;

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
    }
}
