using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;

namespace oracle_winform.Models
{
    public partial class DatabaseObject : ObservableObject
    {
        private string _owner = string.Empty;
        private string _name = string.Empty;
        private DatabaseObjectType _type;
        private ObservableCollection<ColumnItem> _columns = new();
        private bool _isSelected;

        public string Owner
        {
            get => _owner;
            set => SetProperty(ref _owner, value);
        }

        public string Name
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }

        public DatabaseObjectType Type
        {
            get => _type;
            set
            {
                if (SetProperty(ref _type, value))
                {
                    OnPropertyChanged(nameof(Icon));
                    OnPropertyChanged(nameof(IsExecutable));
                }
            }
        }

        public ObservableCollection<ColumnItem> Columns
        {
            get => _columns;
            set => SetProperty(ref _columns, value);
        }

        public bool IsSelected
        {
            get => _isSelected;
            set => SetProperty(ref _isSelected, value);
        }

        // Helper properties
        public string Icon => Type switch
        {
            DatabaseObjectType.Table => "TB",           // Table
            DatabaseObjectType.View => "VW",            // View
            DatabaseObjectType.MaterializedView => "MV", // Materialized View
            DatabaseObjectType.Sequence => "SQ",         // Sequence
            DatabaseObjectType.Function => "FN",         // Function
            DatabaseObjectType.Procedure => "PD",        // Procedure
            DatabaseObjectType.Package => "PK",          // Package
            _ => "A"
        };

        public string TypeDisplayName => Type switch
        {
            DatabaseObjectType.Table => "Table",
            DatabaseObjectType.View => "View",
            DatabaseObjectType.MaterializedView => "Materialized View",
            DatabaseObjectType.Sequence => "Sequence",
            DatabaseObjectType.Function => "Function",
            DatabaseObjectType.Procedure => "Procedure",
            DatabaseObjectType.Package => "Package",
            _ => "Unknown"
        };

        public bool IsExecutable => Type == DatabaseObjectType.Function 
                                  || Type == DatabaseObjectType.Procedure 
                                  || Type == DatabaseObjectType.Package;
    }
}
