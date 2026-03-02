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
            BindableProperty.Create(nameof(Privileges), typeof(ObservableCollection<PrivilegeItem>), typeof(PrivilegeManagementPanel), new ObservableCollection<PrivilegeItem>(), propertyChanged: OnPrivilegesChanged);

        public static readonly BindableProperty CurrentPrivilegesProperty =
            BindableProperty.Create(nameof(CurrentPrivileges), typeof(ObservableCollection<string>), typeof(PrivilegeManagementPanel), new ObservableCollection<string>());

        public static readonly BindableProperty CurrentColumnsProperty =
            BindableProperty.Create(nameof(CurrentColumns), typeof(ObservableCollection<ColumnItem>), typeof(PrivilegeManagementPanel), new ObservableCollection<ColumnItem>());

        public static readonly BindableProperty ColumnPrivilegeGroupsProperty =
            BindableProperty.Create(nameof(ColumnPrivilegeGroups), typeof(ObservableCollection<ColumnPrivilegeGroup>), typeof(PrivilegeManagementPanel), new ObservableCollection<ColumnPrivilegeGroup>());

        public static readonly BindableProperty IsColumnPermissionsEnabledProperty =
            BindableProperty.Create(nameof(IsColumnPermissionsEnabled), typeof(bool), typeof(PrivilegeManagementPanel), false);

        public static readonly BindableProperty GrantCommandProperty =
            BindableProperty.Create(nameof(GrantCommand), typeof(IRelayCommand), typeof(PrivilegeManagementPanel), null);

        public static readonly BindableProperty RevokeCommandProperty =
            BindableProperty.Create(nameof(RevokeCommand), typeof(IRelayCommand), typeof(PrivilegeManagementPanel), null);

        public static readonly BindableProperty HasAnyPrivilegesSelectedProperty =
            BindableProperty.Create(nameof(HasAnyPrivilegesSelected), typeof(bool), typeof(PrivilegeManagementPanel), false);

        public static readonly BindableProperty ShowWithGrantOptionsProperty =
            BindableProperty.Create(nameof(ShowWithGrantOptions), typeof(bool), typeof(PrivilegeManagementPanel), false, propertyChanged: OnShowWithGrantOptionsChanged);

        public static readonly BindableProperty GrantOptionPrivilegesProperty =
            BindableProperty.Create(nameof(GrantOptionPrivileges), typeof(ObservableCollection<PrivilegeItem>), typeof(PrivilegeManagementPanel), new ObservableCollection<PrivilegeItem>());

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

        public ObservableCollection<ColumnPrivilegeGroup> ColumnPrivilegeGroups
        {
            get => (ObservableCollection<ColumnPrivilegeGroup>)GetValue(ColumnPrivilegeGroupsProperty);
            set => SetValue(ColumnPrivilegeGroupsProperty, value);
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

        public IRelayCommand RevokeCommand
        {
            get => (IRelayCommand)GetValue(RevokeCommandProperty);
            set => SetValue(RevokeCommandProperty, value);
        }

        public bool HasAnyPrivilegesSelected
        {
            get => (bool)GetValue(HasAnyPrivilegesSelectedProperty);
            set => SetValue(HasAnyPrivilegesSelectedProperty, value);
        }

        public bool ShowWithGrantOptions
        {
            get => (bool)GetValue(ShowWithGrantOptionsProperty);
            set => SetValue(ShowWithGrantOptionsProperty, value);
        }

        public ObservableCollection<PrivilegeItem> GrantOptionPrivileges
        {
            get => (ObservableCollection<PrivilegeItem>)GetValue(GrantOptionPrivilegesProperty);
            set => SetValue(GrantOptionPrivilegesProperty, value);
        }

        public PrivilegeManagementPanel()
        {
            InitializeComponent();
        }

        private static void OnShowWithGrantOptionsChanged(BindableObject bindable, object oldValue, object newValue)
        {
            if (bindable is PrivilegeManagementPanel panel && newValue is bool show)
            {
                if (show)
                {
                    panel.UpdateGrantOptionPrivileges();
                }
            }
        }

        private void UpdateGrantOptionPrivileges()
        {
            GrantOptionPrivileges.Clear();

            if (Privileges == null) return;

            foreach (var priv in Privileges.Where(p => p.IsChecked))
            {
                GrantOptionPrivileges.Add(new PrivilegeItem
                {
                    Name = priv.Name,
                    IsChecked = false
                });
            }
        }

        private static void OnPrivilegesChanged(BindableObject bindable, object oldValue, object newValue)
        {
            if (bindable is PrivilegeManagementPanel panel && newValue is ObservableCollection<PrivilegeItem> privileges)
            {
                foreach (var privilege in privileges)
                {
                    privilege.PropertyChanged += (s, e) =>
                    {
                        if (e.PropertyName == nameof(PrivilegeItem.IsChecked))
                        {
                            panel.UpdateHasAnyPrivilegesSelected();
                            if (panel.ShowWithGrantOptions)
                            {
                                panel.UpdateGrantOptionPrivileges();
                            }
                        }
                    };
                }
            }
        }

        private void UpdateHasAnyPrivilegesSelected()
        {
            HasAnyPrivilegesSelected = Privileges?.Any(p => p.IsChecked) ?? false;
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
