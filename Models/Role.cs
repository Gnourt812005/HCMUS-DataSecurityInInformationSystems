using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace oracle_access_control.Models
{
    public class Role : INotifyPropertyChanged
    {
        private string _name = string.Empty;
        private int _grantedUsers;
        private DateTime _created;

        public string Name
        {
            get => _name;
            set
            {
                if (_name != value)
                {
                    _name = value;
                    OnPropertyChanged();
                }
            }
        }

        public int GrantedUsers
        {
            get => _grantedUsers;
            set
            {
                if (_grantedUsers != value)
                {
                    _grantedUsers = value;
                    OnPropertyChanged();
                }
            }
        }

        public DateTime Created
        {
            get => _created;
            set
            {
                if (_created != value)
                {
                    _created = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(CreatedFormatted));
                }
            }
        }

        public string CreatedFormatted => Created.ToString("yyyy-MM-dd");

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
