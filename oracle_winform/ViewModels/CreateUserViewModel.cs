//using CommunityToolkit.Mvvm.ComponentModel;
//using CommunityToolkit.Mvvm.Input;
//using oracle_winform.Models;
//using oracle_winform.Views.Components;
//using System.Collections.ObjectModel;

//namespace oracle_winform.ViewModels
//{
//	public partial class CreateUserViewModel : BaseViewModel
//	{
//		[ObservableProperty]
//		User user;

//		[ObservableProperty]
//		private string username;

//		[ObservableProperty]
//		string password;

//		[ObservableProperty]
//		string confirmedPassword;

//		[ObservableProperty]
//		int status = 0;

//		[ObservableProperty]
//		string defaultTablespace = "USERS";

//		[ObservableProperty]
//		string temporaryTablespace = "TEMP";

//		[ObservableProperty]
//		string profile = "DEFAULT";

//		[ObservableProperty]
//		ObservableCollection<string> availableRoles = new();

//		[ObservableProperty]
//		ObservableCollection<string> assignedRoles = new();

//		[ObservableProperty]
//		ObservableCollection<DatabaseObject> databaseObjects = new();

//		[ObservableProperty]
//		ObservableCollection<PrivilegeItem> privileges = new();

//		[ObservableProperty]
//		ObservableCollection<string> currentPrivileges = new();

//		public CreateUserViewModel()
//		{
//			Title = "Create New User";
//			User = new User();
//			LoadRolesData();
//			LoadPrivilegesData();
//		}
//		// Công tắc lưu user mới tạo
//		[RelayCommand]
//		async Task SaveUserAsync()
//		{
//			if (Password == ConfirmedPassword)
//			{
//				User.Username = Username;
//				User.Password = Password;
//				User.Status = Status;
//				User.DefaultTablespace = DefaultTablespace;
//				User.TemporaryTablespace = TemporaryTablespace;
//				User.Profile = Profile;
//				User.Roles = AssignedRoles;

//				await Shell.Current.DisplayAlert("Successful", "Save successfull", "OK");
//				await Shell.Current.GoToAsync("..", new Dictionary<string, object>
//				{
//					{"SaveUser", User }
//				});
//			}
//		}

//		// Logic chuyển tab(General, Roles, Privileges)
//		[ObservableProperty]
//		[NotifyPropertyChangedFor(nameof(IsGeneralTabActive), nameof(IsUsersTabActive), nameof(IsPrivilegesTabActive))]
//		private string selectedTab = "General";
//		[RelayCommand]
//		async Task SelectTab(string tabName)
//		{
//			SelectedTab = tabName;
//		}
//		public bool IsGeneralTabActive => SelectedTab == "General";
//		public bool IsUsersTabActive => SelectedTab == "Roles";
//		public bool IsPrivilegesTabActive => SelectedTab == "Privileges";

//		// Assign roles cho user
//		void LoadRolesData()
//		{
//			AvailableRoles = new ObservableCollection<string>
//			{
//				"CONNECT", "RESOURCE", "DBA", "R_STUDENT", "R_TEACHER", "R_ADMIN"
//			};
//			AssignedRoles = new ObservableCollection<string> { };
//		}

//		void LoadPrivilegesData()
//		{
//			DatabaseObjects = new ObservableCollection<DatabaseObject>
//			{
//				new DatabaseObject
//				{
//					Name = "EMPLOYEES",
//					Type = DatabaseObjectType.Table,
//					Columns = new ObservableCollection<ColumnItem>
//					{
//						new ColumnItem { Name = "EMPLOYEE_ID", IsChecked=false},
//						new ColumnItem { Name = "FIRST_NAME", IsChecked=false},
//						new ColumnItem { Name = "LAST_NAME", IsChecked=false},
//						new ColumnItem { Name = "EMAIL", IsChecked = false },
//						new ColumnItem { Name = "SALARY", IsChecked = false },
//						new ColumnItem { Name = "PHONE_NUMBER", IsChecked = false}
//					}
//				},
//				new DatabaseObject
//				{
//					Name = "DEPARTMENTS",
//					Type = DatabaseObjectType.Table,
//					Columns = new ObservableCollection<ColumnItem>
//					{
//						new ColumnItem { Name = "DEPARTMENT_ID", IsChecked = false },
//						new ColumnItem { Name = "DEPARTMENT_NAME", IsChecked = false },
//						new ColumnItem { Name = "MANAGER_ID", IsChecked = false }
//					}
//				},
//				new DatabaseObject
//				{
//					Name = "STUDENTS",
//					Type = DatabaseObjectType.Table,
//					Columns = new ObservableCollection<ColumnItem>
//					{
//						new ColumnItem { Name = "STUDENT_ID", IsChecked = false },
//						new ColumnItem { Name = "NAME", IsChecked = false },
//						new ColumnItem { Name = "GPA", IsChecked = false }
//					}
//				},
//				new DatabaseObject { Name = "V_EMPLOYEES", Type = DatabaseObjectType.View },
//				new DatabaseObject { Name = "V_DEPARTMENTS", Type = DatabaseObjectType.View },
//				new DatabaseObject { Name = "GET_EMPLOYEE", Type = DatabaseObjectType.Function },
//				new DatabaseObject { Name = "UPDATE_SALARY", Type = DatabaseObjectType.Procedure },
//				new DatabaseObject { Name = "VIEW_SALARY", Type = DatabaseObjectType.Function}
//			};

//			Privileges = new ObservableCollection<PrivilegeItem>
//			{
//				new PrivilegeItem { Name = "SELECT", IsChecked = false },
//				new PrivilegeItem { Name = "INSERT", IsChecked = false },
//				new PrivilegeItem { Name = "UPDATE", IsChecked = false },
//				new PrivilegeItem { Name = "DELETE", IsChecked = false },
//				new PrivilegeItem { Name = "EXECUTE", IsChecked = false },
//				new PrivilegeItem { Name = "ALTER", IsChecked = false },
//				new PrivilegeItem { Name = "INDEX", IsChecked = false },
//				new PrivilegeItem { Name = "REFERENCES", IsChecked = false }
//			};
//		}

//		[RelayCommand]
//		async Task GrantPrivilegeAsync()
//		{

//		}

//	}
//}
