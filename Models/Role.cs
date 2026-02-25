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
        [NotifyPropertyChangedFor(nameof(HasPasswordDisplay))]
        private string _password = string.Empty;

        // Role lồng role
        [ObservableProperty]
        private ObservableCollection<Role> _childRoles = new();

        // Privileges gán trực tiếp cho role
        [ObservableProperty]
        private ObservableCollection<Privilege> _privileges = new();

        public string CreatedFormatted => Created.ToString("yyyy-MM-dd");

        public string HasPasswordDisplay => !string.IsNullOrEmpty(Password) ? "Yes" : "No";
    }
}
