using CommunityToolkit.Mvvm.Input;
using oracle_access_control.Models;
using oracle_access_control.Views.Components;
using System.Collections.ObjectModel;

namespace oracle_access_control.Views.Components
{
    public partial class PrivilegeManagementPanel : ContentView
    {
        public static readonly BindableProperty DatabaseObjectsProperty =
            BindableProperty.Create(nameof(DatabaseObjects), typeof(ObservableCollection<DatabaseObject>), typeof(PrivilegeManagementPanel), new ObservableCollection<DatabaseObject>());

        public static readonly BindableProperty PrivilegesProperty =
            BindableProperty.Create(nameof(Privileges), typeof(ObservableCollection<PrivilegeItem>), typeof(PrivilegeManagementPanel), new ObservableCollection<PrivilegeItem>());

        public static readonly BindableProperty CurrentPrivilegesProperty =
            BindableProperty.Create(nameof(CurrentPrivileges), typeof(ObservableCollection<string>), typeof(PrivilegeManagementPanel), new ObservableCollection<string>());

        public static readonly BindableProperty GrantCommandProperty =
            BindableProperty.Create(nameof(GrantCommand), typeof(IRelayCommand), typeof(PrivilegeManagementPanel), null);

        private DatabaseObject? _selectedObject;
        private readonly ObservableCollection<ColumnItem> _currentColumns = new();
        private bool _isColumnPermissionsEnabled;

        public ObservableCollection<DatabaseObject> DatabaseObjects
        {
            get => (ObservableCollection<DatabaseObject>)GetValue(DatabaseObjectsProperty);
            set => SetValue(DatabaseObjectsProperty, value);
        }

        public ObservableCollection<PrivilegeItem> Privileges
        {
            get => (ObservableCollection<PrivilegeItem>)GetValue(PrivilegesProperty);
            set => SetValue(PrivilegesProperty, value);
        }

        public ObservableCollection<string> CurrentPrivileges
        {
            get => (ObservableCollection<string>)GetValue(CurrentPrivilegesProperty);
            set => SetValue(CurrentPrivilegesProperty, value);
        }

        public IRelayCommand GrantCommand
        {
            get => (IRelayCommand)GetValue(GrantCommandProperty);
            set => SetValue(GrantCommandProperty, value);
        }

        public ObservableCollection<ColumnItem> CurrentColumns => _currentColumns;

        public bool IsColumnPermissionsEnabled
        {
            get => _isColumnPermissionsEnabled;
            private set
            {
                if (_isColumnPermissionsEnabled != value)
                {
                    _isColumnPermissionsEnabled = value;
                    OnPropertyChanged(nameof(IsColumnPermissionsEnabled));
                }
            }
        }

        public PrivilegeManagementPanel()
        {
            InitializeComponent();

            // Subscribe to privilege changes
            PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(Privileges))
                {
                    SubscribeToPrivilegeChanges();
                }
            };
        }

        private void SubscribeToPrivilegeChanges()
        {
            foreach (var privilege in Privileges)
            {
                privilege.PropertyChanged -= OnPrivilegeChanged;
                privilege.PropertyChanged += OnPrivilegeChanged;
            }
            UpdateColumnPermissionsState();
        }

        private void OnPrivilegeChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(PrivilegeItem.IsChecked))
            {
                UpdateColumnPermissionsState();
            }
        }

        private void UpdateColumnPermissionsState()
        {
            var selectChecked = Privileges.FirstOrDefault(p => p.Name == "SELECT")?.IsChecked ?? false;
            var updateChecked = Privileges.FirstOrDefault(p => p.Name == "UPDATE")?.IsChecked ?? false;

            IsColumnPermissionsEnabled = selectChecked || updateChecked;
        }

        private void OnObjectTapped(object? sender, EventArgs e)
        {
            if (sender is not View view || view.BindingContext is not DatabaseObject obj)
                return;

            // Unselect previous
            if (_selectedObject != null)
            {
                _selectedObject.IsSelected = false;
            }

            // Select new
            obj.IsSelected = true;
            _selectedObject = obj;

            // Update columns
            _currentColumns.Clear();
            foreach (var column in obj.Columns)
            {
                _currentColumns.Add(column);
            }

            OnPropertyChanged(nameof(CurrentColumns));
        }
    }
}
