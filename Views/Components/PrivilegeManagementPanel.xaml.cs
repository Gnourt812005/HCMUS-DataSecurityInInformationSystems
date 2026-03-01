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

        public static readonly BindableProperty CurrentColumnsProperty =
            BindableProperty.Create(nameof(CurrentColumns), typeof(ObservableCollection<ColumnItem>), typeof(PrivilegeManagementPanel), new ObservableCollection<ColumnItem>());

        public static readonly BindableProperty IsColumnPermissionsEnabledProperty =
            BindableProperty.Create(nameof(IsColumnPermissionsEnabled), typeof(bool), typeof(PrivilegeManagementPanel), false);

        public static readonly BindableProperty GrantCommandProperty =
            BindableProperty.Create(nameof(GrantCommand), typeof(IRelayCommand), typeof(PrivilegeManagementPanel), null);

        private DatabaseObject? _selectedObject;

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

        public ObservableCollection<ColumnItem> CurrentColumns
        {
            get => (ObservableCollection<ColumnItem>)GetValue(CurrentColumnsProperty);
            set => SetValue(CurrentColumnsProperty, value);
        }

        public bool IsColumnPermissionsEnabled
        {
            get => (bool)GetValue(IsColumnPermissionsEnabledProperty);
            set => SetValue(IsColumnPermissionsEnabledProperty, value);
        }

        public IRelayCommand GrantCommand
        {
            get => (IRelayCommand)GetValue(GrantCommandProperty);
            set => SetValue(GrantCommandProperty, value);
        }

        public PrivilegeManagementPanel()
        {
            InitializeComponent();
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

        }
    }
}
