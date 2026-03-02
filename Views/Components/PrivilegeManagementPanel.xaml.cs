using CommunityToolkit.Mvvm.Input;
using oracle_access_control.Models;
using oracle_access_control.Views.Components;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace oracle_access_control.Views.Components
{
    public partial class PrivilegeManagementPanel : ContentView
    {
        public static readonly BindableProperty DatabaseObjectsProperty =
            BindableProperty.Create(nameof(DatabaseObjects), typeof(ObservableCollection<DatabaseObject>), typeof(PrivilegeManagementPanel), new ObservableCollection<DatabaseObject>());

        public static readonly BindableProperty PrivilegesProperty =
            BindableProperty.Create(nameof(Privileges), typeof(ObservableCollection<PrivilegeItem>), typeof(PrivilegeManagementPanel), new ObservableCollection<PrivilegeItem>(), propertyChanged: OnPrivilegesChanged);

        public static readonly BindableProperty DisplayPrivilegesProperty =
            BindableProperty.Create(nameof(DisplayPrivileges), typeof(ObservableCollection<string>), typeof(PrivilegeManagementPanel), new ObservableCollection<string>());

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

        // NEW: Search and Pagination Properties
        public static readonly BindableProperty ObjectSearchTextProperty =
            BindableProperty.Create(nameof(ObjectSearchText), typeof(string), typeof(PrivilegeManagementPanel), string.Empty);

        public static readonly BindableProperty SearchObjectsCommandProperty =
            BindableProperty.Create(nameof(SearchObjectsCommand), typeof(ICommand), typeof(PrivilegeManagementPanel), null);

        public static readonly BindableProperty ObjectsCurrentPageProperty =
            BindableProperty.Create(nameof(ObjectsCurrentPage), typeof(int), typeof(PrivilegeManagementPanel), 1);

        public static readonly BindableProperty ObjectsTotalPagesProperty =
            BindableProperty.Create(nameof(ObjectsTotalPages), typeof(int), typeof(PrivilegeManagementPanel), 1);

        public static readonly BindableProperty NextObjectsPageCommandProperty =
            BindableProperty.Create(nameof(NextObjectsPageCommand), typeof(ICommand), typeof(PrivilegeManagementPanel), null);

        public static readonly BindableProperty PreviousObjectsPageCommandProperty =
            BindableProperty.Create(nameof(PreviousObjectsPageCommand), typeof(ICommand), typeof(PrivilegeManagementPanel), null);

        // NEW: Filter Properties
        public static readonly BindableProperty ObjectTypesProperty =
            BindableProperty.Create(nameof(ObjectTypes), typeof(ObservableCollection<string>), typeof(PrivilegeManagementPanel), new ObservableCollection<string>());

        public static readonly BindableProperty SelectedObjectTypeProperty =
            BindableProperty.Create(nameof(SelectedObjectType), typeof(string), typeof(PrivilegeManagementPanel), "All Types");

        public static readonly BindableProperty ShowSystemObjectsProperty =
            BindableProperty.Create(nameof(ShowSystemObjects), typeof(bool), typeof(PrivilegeManagementPanel), false);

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

        public ObservableCollection<string> DisplayPrivileges
        {
            get => (ObservableCollection<string>)GetValue(DisplayPrivilegesProperty);
            set => SetValue(DisplayPrivilegesProperty, value);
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

        // NEW: Search and Pagination Properties
        public string ObjectSearchText
        {
            get => (string)GetValue(ObjectSearchTextProperty);
            set => SetValue(ObjectSearchTextProperty, value);
        }

        public ICommand? SearchObjectsCommand
        {
            get => (ICommand?)GetValue(SearchObjectsCommandProperty);
            set => SetValue(SearchObjectsCommandProperty, value);
        }

        public int ObjectsCurrentPage
        {
            get => (int)GetValue(ObjectsCurrentPageProperty);
            set => SetValue(ObjectsCurrentPageProperty, value);
        }

        public int ObjectsTotalPages
        {
            get => (int)GetValue(ObjectsTotalPagesProperty);
            set => SetValue(ObjectsTotalPagesProperty, value);
        }

        public ICommand? NextObjectsPageCommand
        {
            get => (ICommand?)GetValue(NextObjectsPageCommandProperty);
            set => SetValue(NextObjectsPageCommandProperty, value);
        }

        public ICommand? PreviousObjectsPageCommand
        {
            get => (ICommand?)GetValue(PreviousObjectsPageCommandProperty);
            set => SetValue(PreviousObjectsPageCommandProperty, value);
        }

        // NEW: Filter Properties
        public ObservableCollection<string> ObjectTypes
        {
            get => (ObservableCollection<string>)GetValue(ObjectTypesProperty);
            set => SetValue(ObjectTypesProperty, value);
        }

        public string SelectedObjectType
        {
            get => (string)GetValue(SelectedObjectTypeProperty);
            set => SetValue(SelectedObjectTypeProperty, value);
        }

        public bool ShowSystemObjects
        {
            get => (bool)GetValue(ShowSystemObjectsProperty);
            set => SetValue(ShowSystemObjectsProperty, value);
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

