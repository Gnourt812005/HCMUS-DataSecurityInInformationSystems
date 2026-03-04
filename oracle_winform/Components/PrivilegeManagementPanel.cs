using oracle_winform.Models;
using oracle_winform.Types;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Collections.Specialized;

namespace oracle_winform.Components
{
    public partial class PrivilegeManagementPanel : UserControl
    {
        private ObservableCollection<DatabaseObject> _databaseObjects = new();
        private ObservableCollection<PrivilegeItem> _privileges = new();

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public ObservableCollection<DatabaseObject> DatabaseObjects
        {
            get => _databaseObjects;
            set
            {
                if (_databaseObjects != null)
                {
                    _databaseObjects.CollectionChanged -= OnDatabaseObjectsChanged;
                }

                _databaseObjects = value;

                if (_databaseObjects != null)
                {
                    _databaseObjects.CollectionChanged += OnDatabaseObjectsChanged;
                    RefreshObjectsList();
                }
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public ObservableCollection<PrivilegeItem> Privileges
        {
            get => _privileges;
            set
            {
                if (_privileges != null)
                {
                    _privileges.CollectionChanged -= OnPrivilegesChanged;
                }

                _privileges = value;

                if (_privileges != null)
                {
                    _privileges.CollectionChanged += OnPrivilegesChanged;
                    RefreshPrivilegesList();
                }
            }
        }

        // Events
        public event EventHandler? GrantRequested;
        public event EventHandler? RevokeRequested;
        public event EventHandler<DatabaseObject>? ObjectSelected;
        public event EventHandler? SearchRequested;
        public event EventHandler? NextPageRequested;
        public event EventHandler? PreviousPageRequested;
        public event EventHandler<string>? ObjectTypeChanged;
        public event EventHandler<bool>? ShowSystemObjectsChanged;

        private DatabaseObject? _selectedObject;

        public DatabaseObject? SelectedObject
        {
            get => _selectedObject;
            private set
            {
                _selectedObject = value;
                if (value != null)
                {
                    ObjectSelected?.Invoke(this, value);
                }
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int CurrentPage { get; set; } = 1;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int TotalPages { get; set; } = 1;

        public PrivilegeManagementPanel()
        {
            InitializeComponent();
            InitializeObjectTypes();
        }

        private void InitializeObjectTypes()
        {
            cboObjectType.Items.AddRange(new object[]
            {
                "All Types", "TABLE", "VIEW", "MATERIALIZED VIEW",
                "SEQUENCE", "PROCEDURE", "FUNCTION", "PACKAGE"
            });
            cboObjectType.SelectedIndex = 0;
        }

        private void OnDatabaseObjectsChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            RefreshObjectsList();
        }

        private void OnPrivilegesChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            RefreshPrivilegesList();
        }

        private void RefreshObjectsList()
        {
            if (lstObjects.InvokeRequired)
            {
                lstObjects.Invoke(() => RefreshObjectsList());
                return;
            }

            lstObjects.Items.Clear();
            foreach (var obj in DatabaseObjects)
            {
                lstObjects.Items.Add($"{obj.Owner}.{obj.Name}");
            }
        }

        private void RefreshPrivilegesList()
        {
            if (chkPrivileges.InvokeRequired)
            {
                chkPrivileges.Invoke(() => RefreshPrivilegesList());
                return;
            }

            chkPrivileges.Items.Clear();
            foreach (var priv in Privileges)
            {
                chkPrivileges.Items.Add(priv.Name, priv.IsChecked);
            }
        }

        // ==================== PUBLIC API ====================

        /// <summary>
        /// Updates page info and button states
        /// </summary>
        public void UpdatePageInfo(int currentPage, int totalPages)
        {
            CurrentPage = currentPage;
            TotalPages = totalPages;
            lblPageInfo.Text = $"Page {currentPage} / {totalPages}";
            btnPrevious.Enabled = currentPage > 1;
            btnNext.Enabled = currentPage < totalPages;
        }

        /// <summary>
        /// Updates the columns list from ColumnItem collection
        /// </summary>
        public void UpdateColumns(List<ColumnItem> columns)
        {
            if (chkColumns.InvokeRequired)
            {
                chkColumns.Invoke(() => UpdateColumns(columns));
                return;
            }

            chkColumns.Items.Clear();
            foreach (var col in columns)
            {
                chkColumns.Items.Add(col.Name, false);
            }
            UpdateColumnEnabledState();
        }

        /// <summary>
        /// Updates the columns list for column-level privileges (overload)
        /// </summary>
        public void UpdateColumns(List<string> columnNames)
        {
            if (chkColumns.InvokeRequired)
            {
                chkColumns.Invoke(() => UpdateColumns(columnNames));
                return;
            }

            chkColumns.Items.Clear();
            foreach (var colName in columnNames)
            {
                chkColumns.Items.Add(colName, false);
            }
            UpdateColumnEnabledState();
        }

        /// <summary>
        /// ✅ FIXED: Returns List<PrivilegeItem> instead of List<string>
        /// Gets the list of checked PrivilegeItem objects with selected columns
        /// </summary>
        public List<PrivilegeItem> GetCheckedPrivileges()
        {
            var checkedItems = new List<PrivilegeItem>();
            var selectedColumns = GetSelectedColumns();

            for (int i = 0; i < chkPrivileges.CheckedItems.Count; i++)
            {
                string privilegeName = chkPrivileges.CheckedItems[i].ToString() ?? string.Empty;

                // Find the corresponding PrivilegeItem from Privileges collection
                var originalPriv = Privileges.FirstOrDefault(p => p.Name == privilegeName);

                if (originalPriv != null)
                {
                    // Create a copy with selected columns info
                    var privCopy = new PrivilegeItem
                    {
                        Name = originalPriv.Name,
                        IsChecked = true,
                        SupportsColumnLevel = originalPriv.SupportsColumnLevel,
                        GrantedColumns = selectedColumns.Count > 0 ? selectedColumns : null
                    };

                    checkedItems.Add(privCopy);
                }
            }

            return checkedItems;
        }

        /// <summary>
        /// Gets the list of selected privilege names (for display)
        /// </summary>
        public List<string> GetSelectedPrivilegeNames()
        {
            return chkPrivileges.CheckedItems.Cast<string>().ToList();
        }

        /// <summary>
        /// Gets the list of selected column names
        /// </summary>
        public List<string> GetSelectedColumns()
        {
            return chkColumns.CheckedItems.Cast<string>().ToList();
        }

        /// <summary>
        /// Returns whether "With Grant Option" is checked
        /// </summary>
        public bool GetWithGrantOption()
        {
            return chkWithGrantOption.Checked;
        }

        /// <summary>
        /// Gets the currently selected object type
        /// </summary>
        public string GetSelectedObjectType()
        {
            return cboObjectType.SelectedItem?.ToString() ?? "All Types";
        }

        /// <summary>
        /// Returns whether system objects should be shown
        /// </summary>
        public bool GetShowSystemObjects()
        {
            return chkShowSystemObjects.Checked;
        }

        /// <summary>
        /// Gets the search text
        /// </summary>
        public string GetSearchText()
        {
            return txtSearch.Text;
        }

        /// <summary>
        /// Clears all selections
        /// </summary>
        public void ClearSelections()
        {
            for (int i = 0; i < chkPrivileges.Items.Count; i++)
            {
                chkPrivileges.SetItemChecked(i, false);
            }

            for (int i = 0; i < chkColumns.Items.Count; i++)
            {
                chkColumns.SetItemChecked(i, false);
            }

            chkWithGrantOption.Checked = false;
        }

        /// <summary>
        /// Resets the panel to initial state
        /// </summary>
        public void Reset()
        {
            ClearSelections();
            txtSearch.Clear();
            cboObjectType.SelectedIndex = 0;
            chkShowSystemObjects.Checked = false;
            lstObjects.ClearSelected();
            SelectedObject = null;
        }

        private void UpdateColumnEnabledState()
        {
            var hasColumnLevelPriv = Privileges.Any(p => p.IsChecked && p.SupportsColumnLevel);

            if (chkColumns.Items.Count > 0)
            {
                chkColumns.Enabled = hasColumnLevelPriv;
            }
            else
            {
                chkColumns.Enabled = false;
            }
        }

        public void SetCurrentGrantedPrivileges(List<string> grantedPrivileges)
        {
            if (lblCurrentPrivilegesValue.InvokeRequired)
            {
                lblCurrentPrivilegesValue.Invoke(() => SetCurrentGrantedPrivileges(grantedPrivileges));
                return;
            }

            if (SelectedObject == null)
            {
                lblCurrentPrivilegesValue.Text = "Select an object to view current privileges...";
                lblCurrentPrivilegesValue.ForeColor = Color.Gray;
                return;
            }

            if (grantedPrivileges == null || grantedPrivileges.Count == 0)
            {
                lblCurrentPrivilegesValue.Text = $"Object: {SelectedObject.Owner}.{SelectedObject.Name}\n\n❌ No privileges granted to this role yet.";
                lblCurrentPrivilegesValue.ForeColor = Color.Gray;
            }
            else
            {
                var privText = string.Join("\n✓ ", grantedPrivileges);
                lblCurrentPrivilegesValue.Text = $"Object: {SelectedObject.Owner}.{SelectedObject.Name}\n\n✓ {privText}";
                lblCurrentPrivilegesValue.ForeColor = Color.FromArgb(0, 100, 0);
            }

            System.Diagnostics.Debug.WriteLine($"[PrivilegeManagementPanel] Updated current privileges: {grantedPrivileges?.Count ?? 0} privileges");
        }

        public void ClearCurrentPrivileges()
        {
            lblCurrentPrivilegesValue.Text = "Select an object to view current privileges...";
            lblCurrentPrivilegesValue.ForeColor = Color.Gray;
        }

        // Event Handlers
        private void LstObjects_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (lstObjects.SelectedIndex >= 0 && lstObjects.SelectedIndex < DatabaseObjects.Count)
            {
                SelectedObject = DatabaseObjects[lstObjects.SelectedIndex];
                ClearCurrentPrivileges();
            }
        }

        private void ChkPrivileges_ItemCheck(object? sender, ItemCheckEventArgs e)
        {
            if (e.Index >= 0 && e.Index < Privileges.Count)
            {
                var priv = Privileges[e.Index];
                priv.IsChecked = (e.NewValue == CheckState.Checked);
                this.BeginInvoke(() => UpdateColumnEnabledState());
            }
        }

        private void CboObjectType_SelectedIndexChanged(object? sender, EventArgs e)
        {
            var selectedType = cboObjectType.SelectedItem?.ToString();
            if (selectedType != null)
            {
                ObjectTypeChanged?.Invoke(this, selectedType);
            }
        }

        private void ChkShowSystemObjects_CheckedChanged(object? sender, EventArgs e)
        {
            ShowSystemObjectsChanged?.Invoke(this, chkShowSystemObjects.Checked);
        }

        private void TxtSearch_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                SearchRequested?.Invoke(this, EventArgs.Empty);
            }
        }

        private void BtnSearch_Click(object? sender, EventArgs e)
        {
            SearchRequested?.Invoke(this, EventArgs.Empty);
        }

        private void BtnPrevious_Click(object? sender, EventArgs e)
        {
            PreviousPageRequested?.Invoke(this, EventArgs.Empty);
        }

        private void BtnNext_Click(object? sender, EventArgs e)
        {
            NextPageRequested?.Invoke(this, EventArgs.Empty);
        }

        private void BtnGrant_Click(object? sender, EventArgs e)
        {
            GrantRequested?.Invoke(this, EventArgs.Empty);
        }

        private void BtnRevoke_Click(object? sender, EventArgs e)
        {
            RevokeRequested?.Invoke(this, EventArgs.Empty);
        }
    }
}