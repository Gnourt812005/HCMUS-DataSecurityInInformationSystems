using CommunityToolkit.Mvvm.ComponentModel;

namespace oracle_access_control.Models
{
    public partial class Role : ObservableObject
    {
        [ObservableProperty]
        private string _name = string.Empty;

        [ObservableProperty]
        private int _grantedUsers;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(CreatedFormatted))]
        private DateTime _created;

        public string CreatedFormatted => Created.ToString("yyyy-MM-dd");
    }
}
