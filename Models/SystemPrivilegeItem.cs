using CommunityToolkit.Mvvm.ComponentModel;

namespace oracle_access_control.Models
{
    public partial class SystemPrivilegeItem : ObservableObject
    {
        [ObservableProperty]
        private string _name = string.Empty;

        [ObservableProperty]
        private string _description = string.Empty;

        [ObservableProperty]
        private bool _isGranted;

        [ObservableProperty]
        private bool _withAdmin;
    }
}
