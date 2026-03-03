//using CommunityToolkit.Mvvm.ComponentModel;
//using CommunityToolkit.Mvvm.Input;
//using oracle_winform.Models;
//using oracle_winform.Views.Components;
//using System.Collections.ObjectModel;

//namespace oracle_winform.ViewModels
//{
//    [QueryProperty(nameof(User), "SelectedUser")]
//    public partial class UserDetailViewModel : BaseViewModel
//    {
//        [ObservableProperty]
//        User user;

//        [ObservableProperty]
//        private string username;

//        [ObservableProperty]
//        string password;

//        [ObservableProperty]
//        string confirmedPassword;

//        [ObservableProperty]
//        int status;

//        [ObservableProperty]
//        string defaultTablespace;

//        [ObservableProperty]
//        string temporaryTablespace;

//        [ObservableProperty]
//        string profile;

//        [ObservableProperty]
//        ObservableCollection<string> availableRoles = new();

//        [ObservableProperty]
//        ObservableCollection<string> assignedRoles = new();

//        [ObservableProperty]
//        ObservableCollection<DatabaseObject> databaseObjects = new();

//        [ObservableProperty]
//        ObservableCollection<PrivilegeItem> privileges = new();

//        [ObservableProperty]
//        ObservableCollection<string> currentPrivileges = new();

//        // Constructor chạy đầu tiên
//        public UserDetailViewModel()
//        {
//            Title = "User Detail";
//            user = new User();
//            LoadRolesData();
//            LoadPrivilegesData();
//        }
//        // Chạy sau constructor
//        partial void OnUserChanged(User value)
//        {
//            if (value != null)
//            {
//                Title = $"User: {value.Username}";
//                user = value;
//                Username = value.Username;
//                Status = value.Status;
//                DefaultTablespace = value.DefaultTablespace;
//                TemporaryTablespace = value.TemporaryTablespace;
//                Profile = value.Profile;
//                AssignedRoles = User.Roles;
//            }
//            if (AssignedRoles != null)
//                foreach (string role in AssignedRoles)
//                    AvailableRoles.Remove(role);
//        }


//        [RelayCommand]
//        async Task SaveUserAsync()
//        {
//            if (Password == ConfirmedPassword)
//            {
//                User.Username = Username;
//                User.Password = Password;
//                User.Status = Status;
//                User.DefaultTablespace = DefaultTablespace;
//                User.TemporaryTablespace = TemporaryTablespace;
//                User.Profile = Profile;
//                User.Roles = AssignedRoles;

//                await Shell.Current.DisplayAlert("Successful", "Save successfull", "OK");
//                await Shell.Current.GoToAsync("..", new Dictionary<string, object>
//                {
//                    {"UpdateUser", User }
//                });
//            }
//            else await Shell.Current.DisplayAlert("Fail", "Passwords do not match", "OK");
//        }

//        [RelayCommand]
//        async Task DropUserAsync()
//        {
//            await Shell.Current.GoToAsync("..", new Dictionary<string, object>
//            {
//                {"DeletedUser", User }
//            });
//        }

//        [ObservableProperty]
//        [NotifyPropertyChangedFor(nameof(IsGeneralTabActive), nameof(IsUsersTabActive), nameof(IsPrivilegesTabActive))]
//        private string selectedTab = "General";
//        [RelayCommand]
//        async Task SelectTab(string tabName)
//        {
//            SelectedTab = tabName;
//        }

//        public bool IsGeneralTabActive => SelectedTab == "General";
//        public bool IsUsersTabActive => SelectedTab == "Roles";
//        public bool IsPrivilegesTabActive => SelectedTab == "Privileges";

//        void LoadRolesData()
//        {
//            AvailableRoles = new ObservableCollection<string>
//            {
//                "CONNECT", "RESOURCE", "DBA", "R_STUDENT", "R_TEACHER", "R_ADMIN"
//            };
//        }

//        void LoadPrivilegesData()
//        {
//            DatabaseObjects = new ObservableCollection<DatabaseObject>
//            {
//                new DatabaseObject
//                {
//                    Name = "EMPLOYEES",
//                    Type = DatabaseObjectType.Table,
//                    Columns = new ObservableCollection<ColumnItem>
//                    {
//                        new ColumnItem { Name = "EMPLOYEE_ID", IsChecked=false},
//                        new ColumnItem { Name = "FIRST_NAME", IsChecked=false},
//                        new ColumnItem { Name = "LAST_NAME", IsChecked=false},
//                        new ColumnItem { Name = "EMAIL", IsChecked = false },
//                        new ColumnItem { Name = "SALARY", IsChecked = false },
//                        new ColumnItem { Name = "PHONE_NUMBER", IsChecked = false}
//                    }
//                },
//                new DatabaseObject
//                {
//                    Name = "DEPARTMENTS",
//                    Type = DatabaseObjectType.Table,
//                    Columns = new ObservableCollection<ColumnItem>
//                    {
//                        new ColumnItem { Name = "DEPARTMENT_ID", IsChecked = false },
//                        new ColumnItem { Name = "DEPARTMENT_NAME", IsChecked = false },
//                        new ColumnItem { Name = "MANAGER_ID", IsChecked = false }
//                    }
//                },
//                new DatabaseObject
//                {
//                    Name = "STUDENTS",
//                    Type = DatabaseObjectType.Table,
//                    Columns = new ObservableCollection<ColumnItem>
//                    {
//                        new ColumnItem { Name = "STUDENT_ID", IsChecked = false },
//                        new ColumnItem { Name = "NAME", IsChecked = false },
//                        new ColumnItem { Name = "GPA", IsChecked = false }
//                    }
//                },
//                new DatabaseObject { Name = "V_EMPLOYEES", Type = DatabaseObjectType.View },
//                new DatabaseObject { Name = "V_DEPARTMENTS", Type = DatabaseObjectType.View },
//                new DatabaseObject { Name = "GET_EMPLOYEE", Type = DatabaseObjectType.Function },
//                new DatabaseObject { Name = "UPDATE_SALARY", Type = DatabaseObjectType.Procedure },
//                new DatabaseObject { Name = "VIEW_SALARY", Type = DatabaseObjectType.Function}
//            };

//            Privileges = new ObservableCollection<PrivilegeItem>
//            {
//                new PrivilegeItem { Name = "SELECT", IsChecked = false },
//                new PrivilegeItem { Name = "INSERT", IsChecked = false },
//                new PrivilegeItem { Name = "UPDATE", IsChecked = false },
//                new PrivilegeItem { Name = "DELETE", IsChecked = false },
//                new PrivilegeItem { Name = "EXECUTE", IsChecked = false },
//                new PrivilegeItem { Name = "ALTER", IsChecked = false },
//                new PrivilegeItem { Name = "INDEX", IsChecked = false },
//                new PrivilegeItem { Name = "REFERENCES", IsChecked = false }
//            };
//        }

//        [RelayCommand]
//        async Task GrantPrivilegeAsync()
//        {

//        }
//    }
//}
