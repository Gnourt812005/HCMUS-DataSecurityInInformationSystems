using oracle_access_control.Views.Components;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace oracle_access_control.Models
{
    public class DatabaseObject : INotifyPropertyChanged
    {
        private string _name = string.Empty;
        private DatabaseObjectType _type;
        private ObservableCollection<ColumnItem> _columns = new();
        private bool _isSelected;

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

        public DatabaseObjectType Type
        {
            get => _type;
            set
            {
                if (_type != value)
                {
                    _type = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(Icon));
                    OnPropertyChanged(nameof(IsExecutable));
                }
            }
        }

        public ObservableCollection<ColumnItem> Columns
        {
            get => _columns;
            set
            {
                if (_columns != value)
                {
                    _columns = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                if (_isSelected != value)
                {
                    _isSelected = value;
                    OnPropertyChanged();
                }
            }
        }

        // Helper properties
        public string Icon => Type switch
        {
            DatabaseObjectType.Table => "??",
            DatabaseObjectType.View => "??",
            DatabaseObjectType.Function => "??",
            DatabaseObjectType.Procedure => "??",
            _ => "??"
        };

        public bool IsExecutable => Type == DatabaseObjectType.Function || Type == DatabaseObjectType.Procedure;

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
