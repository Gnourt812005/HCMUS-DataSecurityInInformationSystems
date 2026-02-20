using oracle_access_control.Models;
using oracle_access_control.Views.Components;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace oracle_access_control.ViewModels
{
    public class RoleDetailViewModel : BaseViewModel
    {
        private Role? _role;
        private HomeViewModel? _homeViewModel;
        private string _selectedTab = "General";

        // User tab data
        private ObservableCollection<string> _availableUsers = new();
        private ObservableCollection<string> _assignedUsers = new();

        // Privilege tab data
        private ObservableCollection<DatabaseObject> _databaseObjects = new();
        private ObservableCollection<PrivilegeItem> _privileges = new();
        private ObservableCollection<string> _currentPrivileges = new();

        public string CreatedFormatted => Created.ToString("yyyy-MM-dd");

        public ICommand BackCommand { get; }
        public ICommand SelectTabCommand { get; }
        public ICommand GrantPrivilegeCommand { get; }

        public RoleDetailViewModel()
        {
            Title = "Role Details";
            BackCommand = new Command(OnBack);
            SelectTabCommand = new Command<string>(OnSelectTab);
            GrantPrivilegeCommand = new Command(OnGrantPrivilege);
        }


        public Role? Role
        {
            get => _role;
            set
            {
                SetProperty(ref _role, value);
                if (_role != null)
                {
                    RoleName = _role.Name;
                    GrantedUsers = _role.GrantedUsers;
                    Created = _role.Created;
                    Title = $"Role: {_role.Name}";
                    LoadUsersData();
                    LoadPrivilegesData();
                }
            }
        }

        public HomeViewModel? HomeViewModel
        {
            get => _homeViewModel;
            set => SetProperty(ref _homeViewModel, value);
        }

        public string SelectedTab
        {
            get => _selectedTab;
            set
            {
                if (SetProperty(ref _selectedTab, value))
                {
                    // Notify all tab-related properties
                    OnPropertyChanged(nameof(IsGeneralTabActive));
                    OnPropertyChanged(nameof(IsUsersTabActive));
                    OnPropertyChanged(nameof(IsPrivilegesTabActive));
                }
            }
        }

        public bool IsGeneralTabActive => SelectedTab == "General";
        public bool IsUsersTabActive => SelectedTab == "Users";
        public bool IsPrivilegesTabActive => SelectedTab == "Privileges";

        private string _roleName = string.Empty;
        public string RoleName
        {
            get => _roleName;
            set => SetProperty(ref _roleName, value);
        }

        private int _grantedUsers;
        public int GrantedUsers
        {
            get => _grantedUsers;
            set => SetProperty(ref _grantedUsers, value);
        }

        private DateTime _created;
        public DateTime Created
        {
            get => _created;
            set
            {
                SetProperty(ref _created, value);
                OnPropertyChanged(nameof(CreatedFormatted));
            }
        }

        private void OnBack()
        {
            // Call HomeViewModel to go back
            HomeViewModel?.BackToPreviousView();
        }

        private void OnSelectTab(string tabName)
        {
            SelectedTab = tabName;
        }

        public ObservableCollection<string> AvailableUsers
        {
            get => _availableUsers;
            set => SetProperty(ref _availableUsers, value);
        }

        public ObservableCollection<string> AssignedUsers
        {
            get => _assignedUsers;
            set => SetProperty(ref _assignedUsers, value);
        }

        // Load sample users data
        private void LoadUsersData()
        {
            // Available users (not assigned to this role)
            AvailableUsers = new ObservableCollection<string>
            {
                "ADMIN",
                "SCOTT",
                "HR_USER",
                "SALES_USER",
                "DEV_USER",
                "TEST_USER",
                "GUEST"
            };

            // Users already assigned to this role
            AssignedUsers = new ObservableCollection<string>
            {
                "SYSTEM",
                "STUDENT1",
                "STUDENT2",
                "STUDENT3",
                "TEACHER1"
            };
        }


        public ObservableCollection<DatabaseObject> DatabaseObjects
        {
            get => _databaseObjects;
            set => SetProperty(ref _databaseObjects, value);
        }

        public ObservableCollection<PrivilegeItem> Privileges
        {
            get => _privileges;
            set => SetProperty(ref _privileges, value);
        }

        public ObservableCollection<string> CurrentPrivileges
        {
            get => _currentPrivileges;
            set => SetProperty(ref _currentPrivileges, value);
        }


        private void LoadPrivilegesData()
        {
            // Sample database objects
            DatabaseObjects = new ObservableCollection<DatabaseObject>
            {
                new DatabaseObject
                {
                    Name = "EMPLOYEES",
                    Type = DatabaseObjectType.Table,
                    Columns = new ObservableCollection<ColumnItem>
                    {
                        new ColumnItem { Name = "EMPLOYEE_ID", IsChecked = false },
                        new ColumnItem { Name = "FIRST_NAME", IsChecked = false },
                        new ColumnItem { Name = "LAST_NAME", IsChecked = false },
                        new ColumnItem { Name = "EMAIL", IsChecked = false },
                        new ColumnItem { Name = "SALARY", IsChecked = false }
                    }
                },
                new DatabaseObject
                {
                    Name = "DEPARTMENTS",
                    Type = DatabaseObjectType.Table,
                    Columns = new ObservableCollection<ColumnItem>
                    {
                        new ColumnItem { Name = "DEPARTMENT_ID", IsChecked = false },
                        new ColumnItem { Name = "DEPARTMENT_NAME", IsChecked = false },
                        new ColumnItem { Name = "MANAGER_ID", IsChecked = false }
                    }
                },
                new DatabaseObject
                {
                    Name = "STUDENTS",
                    Type = DatabaseObjectType.Table,
                    Columns = new ObservableCollection<ColumnItem>
                    {
                        new ColumnItem { Name = "STUDENT_ID", IsChecked = false },
                        new ColumnItem { Name = "NAME", IsChecked = false },
                        new ColumnItem { Name = "GPA", IsChecked = false }
                    }
                },
                new DatabaseObject { Name = "V_EMPLOYEES", Type = DatabaseObjectType.View },
                new DatabaseObject { Name = "V_DEPARTMENTS", Type = DatabaseObjectType.View },
                new DatabaseObject { Name = "GET_EMPLOYEE", Type = DatabaseObjectType.Function },
                new DatabaseObject { Name = "UPDATE_SALARY", Type = DatabaseObjectType.Procedure }
            };

            // Available privileges
            Privileges = new ObservableCollection<PrivilegeItem>
            {
                new PrivilegeItem { Name = "SELECT", IsChecked = false },
                new PrivilegeItem { Name = "INSERT", IsChecked = false },
                new PrivilegeItem { Name = "UPDATE", IsChecked = false },
                new PrivilegeItem { Name = "DELETE", IsChecked = false },
                new PrivilegeItem { Name = "EXECUTE", IsChecked = false },
                new PrivilegeItem { Name = "ALTER", IsChecked = false },
                new PrivilegeItem { Name = "INDEX", IsChecked = false },
                new PrivilegeItem { Name = "REFERENCES", IsChecked = false }
            };

            CurrentPrivileges = new ObservableCollection<string>();
        }

        // Grant privilege handler
        private void OnGrantPrivilege()
        {
            var selectedPrivileges = Privileges.Where(p => p.IsChecked).Select(p => p.Name);
            var selectedObject = DatabaseObjects.FirstOrDefault(o => o.IsSelected);

            if (selectedObject != null && selectedPrivileges.Any())
            {
                // TODO: Call Oracle service to grant privileges
                System.Diagnostics.Debug.WriteLine($"Granting {string.Join(", ", selectedPrivileges)} on {selectedObject.Name}");
            }
        }
    }
}
