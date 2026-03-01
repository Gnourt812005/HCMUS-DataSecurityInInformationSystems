using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;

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

        [ObservableProperty]
        private bool _hasPassword;

        public string CreatedFormatted => Created.ToString("yyyy-MM-dd");
    }
}
