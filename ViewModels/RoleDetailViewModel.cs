using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using oracle_access_control.Models;
using oracle_access_control.Views.Components;
using System.Collections.ObjectModel;

namespace oracle_access_control.ViewModels
{
    [QueryProperty(nameof(Role), "Role")]
    public partial class RoleDetailViewModel : BaseViewModel
    {
        [ObservableProperty]
        private Role? _role;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsGeneralTabActive), nameof(IsUsersTabActive), nameof(IsPrivilegesTabActive))]
        private string _selectedTab = "General";

        [ObservableProperty]
        private string _roleName = string.Empty;

        [ObservableProperty]
        private int _grantedUsers;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(CreatedFormatted))]
        private DateTime _created;

        [ObservableProperty]
        private ObservableCollection<string> _availableUsers = new();

        [ObservableProperty]
        private ObservableCollection<string> _assignedUsers = new();

        [ObservableProperty]
        private ObservableCollection<DatabaseObject> _databaseObjects = new();

        [ObservableProperty]
        private ObservableCollection<PrivilegeItem> _privileges = new();

        [ObservableProperty]
        private ObservableCollection<string> _currentPrivileges = new();

        public string CreatedFormatted => Created.ToString("yyyy-MM-dd");

        public bool IsGeneralTabActive => SelectedTab == "General";
        public bool IsUsersTabActive => SelectedTab == "Users";
        public bool IsPrivilegesTabActive => SelectedTab == "Privileges";

        public RoleDetailViewModel()
        {
            Title = "Role Details";
        }

        partial void OnRoleChanged(Role? value)
        {
            if (value != null)
            {
                RoleName = value.Name;
                GrantedUsers = value.GrantedUsers;
                Created = value.Created;
                Title = $"Role: {value.Name}";
                LoadUsersData();
                LoadPrivilegesData();
            }
        }

        [RelayCommand]
        private async Task Back()
        {
            await Shell.Current.GoToAsync("..");
        }

        [RelayCommand]
        private void SelectTab(string tabName)
        {
            SelectedTab = tabName;
        }

        [RelayCommand]
        private void Save()
        {
            System.Diagnostics.Debug.WriteLine($"Saving changes for role: {RoleName}");
        }

        [RelayCommand]
        private void Drop()
        {
            System.Diagnostics.Debug.WriteLine($"Dropping role: {RoleName}");
        }

        [RelayCommand]
        private void GrantPrivilege()
        {
            var selectedPrivileges = Privileges.Where(p => p.IsChecked).Select(p => p.Name);
            var selectedObject = DatabaseObjects.FirstOrDefault(o => o.IsSelected);

            if (selectedObject != null && selectedPrivileges.Any())
            {
                System.Diagnostics.Debug.WriteLine($"Granting {string.Join(", ", selectedPrivileges)} on {selectedObject.Name}");
            }
        }

        private void LoadUsersData()
        {
            AvailableUsers = new ObservableCollection<string>
            {
                "ADMIN", "SCOTT", "HR_USER", "SALES_USER", "DEV_USER", "TEST_USER", "GUEST"
            };

            AssignedUsers = new ObservableCollection<string>
            {
                "SYSTEM", "STUDENT1", "STUDENT2", "STUDENT3", "TEACHER1"
            };
        }

        private void LoadPrivilegesData()
        {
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
    }
}
