using oracle_access_control.Models;
using oracle_access_control.Views.Components;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace oracle_access_control.ViewModels
{
    public class ComponentShowcaseViewModel : BaseViewModel
    {
        private bool _isColumnPermissionsEnabled = false;
        private string _selectedTable = "USERS";

        public ComponentShowcaseViewModel()
        {
            Title = "Component Showcase";
            
            InitializeMockData();
            
            SelectTableCommand = new Command<string>(OnSelectTable);
            GrantCommand = new Command(OnGrant);
        }

        public ObservableCollection<string> AvailableRoles { get; set; } = new();
        public ObservableCollection<string> AssignedRoles { get; set; } = new();
        public ObservableCollection<PrivilegeItem> ObjectPrivileges { get; set; } = new();
        public ObservableCollection<ColumnItem> TableColumns { get; set; } = new();
        public ObservableCollection<DatabaseObject> DatabaseObjects { get; set; } = new();
        public ObservableCollection<string> CurrentPrivileges { get; set; } = new();

        public bool IsColumnPermissionsEnabled
        {
            get => _isColumnPermissionsEnabled;
            set => SetProperty(ref _isColumnPermissionsEnabled, value);
        }

        public string SelectedTable
        {
            get => _selectedTable;
            set => SetProperty(ref _selectedTable, value);
        }

        public ICommand SelectTableCommand { get; }
        public ICommand GrantCommand { get; }

        private void InitializeMockData()
        {
            AvailableRoles.Add("CONNECT");
            AvailableRoles.Add("RESOURCE");
            AvailableRoles.Add("DBA");
            AvailableRoles.Add("SELECT_CATALOG_ROLE");
            AvailableRoles.Add("EXECUTE_CATALOG_ROLE");

            AssignedRoles.Add("PUBLIC");
            AssignedRoles.Add("APP_USER");

            ObjectPrivileges.Add(new PrivilegeItem { Name = "SELECT", IsChecked = false });
            ObjectPrivileges.Add(new PrivilegeItem { Name = "INSERT", IsChecked = false });
            ObjectPrivileges.Add(new PrivilegeItem { Name = "UPDATE", IsChecked = false });
            ObjectPrivileges.Add(new PrivilegeItem { Name = "DELETE", IsChecked = false });
            ObjectPrivileges.Add(new PrivilegeItem { Name = "ALTER", IsChecked = false });
            ObjectPrivileges.Add(new PrivilegeItem { Name = "INDEX", IsChecked = false });
            ObjectPrivileges.Add(new PrivilegeItem { Name = "REFERENCES", IsChecked = false });
            ObjectPrivileges.Add(new PrivilegeItem { Name = "EXECUTE", IsChecked = false });

            LoadTableColumns("USERS");
            InitializeDatabaseObjects();
            InitializeCurrentPrivileges();
        }

        private void InitializeDatabaseObjects()
        {
            // Tables
            DatabaseObjects.Add(new DatabaseObject
            {
                Name = "USERS",
                Type = DatabaseObjectType.Table,
                Columns = new ObservableCollection<ColumnItem>
                {
                    new ColumnItem { Name = "ID" },
                    new ColumnItem { Name = "USERNAME" },
                    new ColumnItem { Name = "EMAIL" },
                    new ColumnItem { Name = "PASSWORD" },
                    new ColumnItem { Name = "CREATED_DATE" },
                    new ColumnItem { Name = "STATUS" }
                }
            });

            DatabaseObjects.Add(new DatabaseObject
            {
                Name = "PAYMENTS",
                Type = DatabaseObjectType.Table,
                Columns = new ObservableCollection<ColumnItem>
                {
                    new ColumnItem { Name = "ID" },
                    new ColumnItem { Name = "USER_ID" },
                    new ColumnItem { Name = "AMOUNT" },
                    new ColumnItem { Name = "PAYMENT_DATE" },
                    new ColumnItem { Name = "STATUS" }
                }
            });

            DatabaseObjects.Add(new DatabaseObject
            {
                Name = "ORDERS",
                Type = DatabaseObjectType.Table,
                Columns = new ObservableCollection<ColumnItem>
                {
                    new ColumnItem { Name = "ID" },
                    new ColumnItem { Name = "ORDER_NUMBER" },
                    new ColumnItem { Name = "CUSTOMER_ID" },
                    new ColumnItem { Name = "TOTAL_AMOUNT" },
                    new ColumnItem { Name = "ORDER_DATE" }
                }
            });

            // Views
            DatabaseObjects.Add(new DatabaseObject
            {
                Name = "V_SUMMARY",
                Type = DatabaseObjectType.View,
                Columns = new ObservableCollection<ColumnItem>
                {
                    new ColumnItem { Name = "TOTAL_USERS" },
                    new ColumnItem { Name = "TOTAL_ORDERS" },
                    new ColumnItem { Name = "TOTAL_REVENUE" }
                }
            });

            // Functions
            DatabaseObjects.Add(new DatabaseObject
            {
                Name = "CALCULATE_TOTAL",
                Type = DatabaseObjectType.Function,
                Columns = new ObservableCollection<ColumnItem>()
            });

            // Procedures
            DatabaseObjects.Add(new DatabaseObject
            {
                Name = "UPDATE_USER_STATUS",
                Type = DatabaseObjectType.Procedure,
                Columns = new ObservableCollection<ColumnItem>()
            });
        }

        private void InitializeCurrentPrivileges()
        {
            CurrentPrivileges.Add("SELECT on USERS (all columns)");
            CurrentPrivileges.Add("UPDATE on PAYMENTS (ID, AMOUNT)");
            CurrentPrivileges.Add("INSERT on ORDERS");
        }

        private void LoadTableColumns(string tableName)
        {
            TableColumns.Clear();

            switch (tableName)
            {
                case "USERS":
                    TableColumns.Add(new ColumnItem { Name = "ID", IsChecked = false });
                    TableColumns.Add(new ColumnItem { Name = "USERNAME", IsChecked = false });
                    TableColumns.Add(new ColumnItem { Name = "EMAIL", IsChecked = false });
                    TableColumns.Add(new ColumnItem { Name = "PASSWORD", IsChecked = false });
                    TableColumns.Add(new ColumnItem { Name = "CREATED_DATE", IsChecked = false });
                    TableColumns.Add(new ColumnItem { Name = "STATUS", IsChecked = false });
                    break;
                case "PAYMENTS":
                    TableColumns.Add(new ColumnItem { Name = "ID", IsChecked = false });
                    TableColumns.Add(new ColumnItem { Name = "USER_ID", IsChecked = false });
                    TableColumns.Add(new ColumnItem { Name = "AMOUNT", IsChecked = false });
                    TableColumns.Add(new ColumnItem { Name = "PAYMENT_DATE", IsChecked = false });
                    TableColumns.Add(new ColumnItem { Name = "STATUS", IsChecked = false });
                    break;
                case "ORDERS":
                    TableColumns.Add(new ColumnItem { Name = "ID", IsChecked = false });
                    TableColumns.Add(new ColumnItem { Name = "ORDER_NUMBER", IsChecked = false });
                    TableColumns.Add(new ColumnItem { Name = "CUSTOMER_ID", IsChecked = false });
                    TableColumns.Add(new ColumnItem { Name = "TOTAL_AMOUNT", IsChecked = false });
                    TableColumns.Add(new ColumnItem { Name = "ORDER_DATE", IsChecked = false });
                    break;
                case "V_SUMMARY":
                    TableColumns.Add(new ColumnItem { Name = "TOTAL_USERS", IsChecked = false });
                    TableColumns.Add(new ColumnItem { Name = "TOTAL_ORDERS", IsChecked = false });
                    TableColumns.Add(new ColumnItem { Name = "TOTAL_REVENUE", IsChecked = false });
                    break;
            }
        }

        private void OnSelectTable(string tableName)
        {
            SelectedTable = tableName;
            LoadTableColumns(tableName);
        }

        private void OnGrant()
        {
            var selectedPrivileges = ObjectPrivileges.Where(p => p.IsChecked).Select(p => p.Name);
            var selectedColumns = TableColumns.Where(c => c.IsChecked).Select(c => c.Name);
            System.Diagnostics.Debug.WriteLine($"Grant on {SelectedTable}: {string.Join(", ", selectedPrivileges)}");
        }
    }
}
