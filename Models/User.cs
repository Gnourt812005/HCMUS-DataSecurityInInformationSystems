using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;

namespace oracle_access_control.Models
{
    public partial class User : ObservableObject
    {
        // 1.username
        [ObservableProperty]
        private string username;
        // 2.password
        [ObservableProperty]
        private string password;
        // 3.createdAt
        [ObservableProperty]
        private DateTime createdAt = DateTime.Now;
        // 4.profile
        [ObservableProperty]
        private string profile = "DEFAULT";
        // 5.status
        [ObservableProperty]
        private int status = 0;
        // 6.defaultTablespace
        [ObservableProperty]
        private string defaultTablespace = "USERS";
        // 7.temporaryTablespace
        [ObservableProperty]
        private string temporaryTablespace = "TEMP";
        // 8.quotaLimit
        [ObservableProperty]
        private string quotaLimit = "UNLIMITED";
        // 9.Roles
        [ObservableProperty]
        ObservableCollection<string> roles = new();

        public string StatusDisplay => Status switch
        {
            0 => "OPEN",
            1 => "LOCKED",
            2 => "EXPIRED",
            3 => "LOCKED & EXPIRED",
            _ => "UNKOWN"
        };
    }
}
