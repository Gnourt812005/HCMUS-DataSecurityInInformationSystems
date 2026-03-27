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
        
        // Track dynamically created column CheckedListBoxes for each privilege
        private Dictionary<string, CheckedListBox> _columnCheckBoxes = new();
        private Dictionary<string, CheckBox> _privilegeCheckBoxes = new();
        private Dictionary<string, Panel> _columnPanels = new();


        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool ShowGrantOption 
        { 
            get => _showGrantOption;
            set
            {
                if (_showGrantOption != value)
                {
                    _showGrantOption = value;
                    // Apply visibility immediately when property changes
                    ApplyGrantOptionVisibility();
                }
            }
        }

        private bool _showGrantOption = true;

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

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            // Apply visibility based on initial ShowGrantOption value
            ApplyGrantOptionVisibility();
            
            // Initialize grant option privileges visibility based on checkbox state
            if (chkWithGrantOption != null)
            {
                chkGrantOptionPrivileges.Visible = chkWithGrantOption.Checked;
            }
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

        private void ApplyGrantOptionVisibility()
        {
            // Find and hide grant option controls if ShowGrantOption is false
            try
            {
                // Method 2: Hide individual controls for grant options
                if (chkWithGrantOption != null)
                {
                    chkWithGrantOption.Visible = ShowGrantOption;
                    System.Diagnostics.Debug.WriteLine($"[ApplyGrantOptionVisibility] chkWithGrantOption visibility set to {ShowGrantOption}");
                }

                if (chkGrantOptionPrivileges != null)
                {
                    chkGrantOptionPrivileges.Visible = ShowGrantOption;
                    System.Diagnostics.Debug.WriteLine($"[ApplyGrantOptionVisibility] chkGrantOptionPrivileges visibility set to {ShowGrantOption}");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[PrivilegeManagementPanel] Error applying grant option visibility: {ex.Message}");
            }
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
            if (flpPrivileges.InvokeRequired)
            {
                flpPrivileges.Invoke(() => RefreshPrivilegesList());
                return;
            }

            // Clear existing controls
            flpPrivileges.SuspendLayout();
            flpPrivileges.Controls.Clear();
            _privilegeCheckBoxes.Clear();
            _columnCheckBoxes.Clear();
            _columnPanels.Clear();

            foreach (var priv in Privileges)
            {
                // Create CheckBox for privilege
                var chkPrivilege = new CheckBox
                {
                    Text = priv.Name,
                    Checked = priv.IsChecked,
                    AutoSize = true,
                    Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                    Margin = new Padding(5, 5, 5, 0),
                    Width = 120,
                    Tag = priv
                };

                // Wire up CheckedChanged event
                chkPrivilege.CheckedChanged += ChkPrivilege_CheckedChanged;

                flpPrivileges.Controls.Add(chkPrivilege);
                _privilegeCheckBoxes[priv.Name] = chkPrivilege;

                // If privilege supports column-level, prepare column panel (hidden initially)
                if (priv.SupportsColumnLevel)
                {
                    var columnPanel = CreateColumnPanel(priv);
                    flpPrivileges.Controls.Add(columnPanel);
                    _columnPanels[priv.Name] = columnPanel;
                    
                    System.Diagnostics.Debug.WriteLine($"[RefreshPrivilegesList] Created column panel for {priv.Name}");
                }
            }

            flpPrivileges.ResumeLayout();
            UpdateGrantOptionPrivilegesList();
        }

        private Panel CreateColumnPanel(PrivilegeItem privilege)
        {
            var panel = new Panel
            {
                Width = flpPrivileges.Width - 40,
                Height = 115,
                Visible = false,
                Margin = new Padding(15, 0, 5, 10),
                BorderStyle = BorderStyle.None,
                BackColor = Color.FromArgb(245, 245, 245)
            };

            // CheckedListBox for columns
            var chkColumns = new CheckedListBox
            {
                CheckOnClick = true,
                MultiColumn = true,
                ColumnWidth = 160,
                BorderStyle = BorderStyle.FixedSingle,
                Location = new Point(2, 2),
                Width = panel.Width - 4,
                Height = 115,
                Tag = privilege.Name,
                BackColor = Color.White
            };

            panel.Controls.Add(chkColumns);

            _columnCheckBoxes[privilege.Name] = chkColumns;

            System.Diagnostics.Debug.WriteLine($"[CreateColumnPanel] Created panel for {privilege.Name} with size {panel.Width}x{panel.Height}");

            return panel;
        }

        private void ChkPrivilege_CheckedChanged(object? sender, EventArgs e)
        {
            if (sender is not CheckBox chk || chk.Tag is not PrivilegeItem priv)
                return;

            // Update privilege IsChecked state
            priv.IsChecked = chk.Checked;

            System.Diagnostics.Debug.WriteLine($"[ChkPrivilege_CheckedChanged] {priv.Name} checked: {chk.Checked}, SupportsColumnLevel: {priv.SupportsColumnLevel}");

            // Show/hide column panel if privilege supports column-level
            if (priv.SupportsColumnLevel && _columnPanels.TryGetValue(priv.Name, out var columnPanel))
            {
                columnPanel.Visible = chk.Checked;
                
                if (_columnCheckBoxes.TryGetValue(priv.Name, out var chkColumns))
                {
                    System.Diagnostics.Debug.WriteLine($"[ChkPrivilege_CheckedChanged] Column CheckedListBox for {priv.Name} has {chkColumns.Items.Count} items");
                }
                
                System.Diagnostics.Debug.WriteLine($"[ChkPrivilege_CheckedChanged] Panel for {priv.Name} visible: {columnPanel.Visible}");
            }
            else if (priv.SupportsColumnLevel)
            {
                System.Diagnostics.Debug.WriteLine($"[ChkPrivilege_CheckedChanged] WARNING: Panel not found for {priv.Name}");
            }

            // Update grant option privileges list
            UpdateGrantOptionPrivilegesList();
        }

        /// <summary>
        /// Updates the grant option privileges CheckedListBox with currently selected privileges
        /// </summary>
        private void UpdateGrantOptionPrivilegesList()
        {
            if (chkGrantOptionPrivileges.InvokeRequired)
            {
                chkGrantOptionPrivileges.Invoke(() => UpdateGrantOptionPrivilegesList());
                return;
            }

            // Save currently checked items
            var previouslyChecked = chkGrantOptionPrivileges.CheckedItems.Cast<string>().ToHashSet();

            chkGrantOptionPrivileges.Items.Clear();

            // Add all checked privileges from main list
            foreach (var kvp in _privilegeCheckBoxes)
            {
                if (kvp.Value.Checked)
                {
                    var privilegeName = kvp.Key;
                    
                    // Add to grant option list
                    bool wasChecked = previouslyChecked.Contains(privilegeName);
                    chkGrantOptionPrivileges.Items.Add(privilegeName, wasChecked);
                }
            }

            System.Diagnostics.Debug.WriteLine($"[UpdateGrantOptionPrivilegesList] Updated with {chkGrantOptionPrivileges.Items.Count} privileges");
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
        /// Updates all column CheckedListBoxes with the same column list
        /// </summary>
        public void UpdateColumns(List<ColumnItem> columns)
        {
            if (flpPrivileges.InvokeRequired)
            {
                flpPrivileges.Invoke(() => UpdateColumns(columns));
                return;
            }

            System.Diagnostics.Debug.WriteLine($"[UpdateColumns] Updating {_columnCheckBoxes.Count} column CheckedListBoxes with {columns.Count} columns");

            foreach (var kvp in _columnCheckBoxes)
            {
                kvp.Value.Items.Clear();
                foreach (var col in columns)
                {
                    kvp.Value.Items.Add(col.Name, false);
                }
                System.Diagnostics.Debug.WriteLine($"[UpdateColumns] Added {columns.Count} columns to {kvp.Key}");
            }
        }

        /// <summary>
        /// Updates all column CheckedListBoxes (overload)
        /// </summary>
        public void UpdateColumns(List<string> columnNames)
        {
            if (flpPrivileges.InvokeRequired)
            {
                flpPrivileges.Invoke(() => UpdateColumns(columnNames));
                return;
            }

            System.Diagnostics.Debug.WriteLine($"[UpdateColumns] Updating {_columnCheckBoxes.Count} column CheckedListBoxes with {columnNames.Count} columns");

            foreach (var kvp in _columnCheckBoxes)
            {
                kvp.Value.Items.Clear();
                foreach (var colName in columnNames)
                {
                    kvp.Value.Items.Add(colName, false);
                }
                System.Diagnostics.Debug.WriteLine($"[UpdateColumns] Added {columnNames.Count} columns to {kvp.Key}");
            }
        }

        /// <summary>
        /// Gets the list of checked PrivilegeItem objects with their selected columns
        /// </summary>
        public List<PrivilegeItem> GetCheckedPrivileges()
        {
            var checkedItems = new List<PrivilegeItem>();

            foreach (var kvp in _privilegeCheckBoxes)
            {
                var chk = kvp.Value;
                if (!chk.Checked)
                    continue;

                var priv = (PrivilegeItem)chk.Tag;

                var privCopy = new PrivilegeItem
                {
                    Name = priv.Name,
                    IsChecked = true,
                    SupportsColumnLevel = priv.SupportsColumnLevel,
                    GrantedColumns = null
                };

                // Get selected columns for this specific privilege
                if (_columnCheckBoxes.TryGetValue(priv.Name, out var columnCheckBox))
                {
                    var selectedColumns = columnCheckBox.CheckedItems.Cast<string>().ToList();
                    if (selectedColumns.Count > 0)
                    {
                        privCopy.GrantedColumns = selectedColumns;
                    }
                }

                checkedItems.Add(privCopy);
            }

            return checkedItems;
        }

        /// <summary>
        /// Gets the list of selected privilege names (for display)
        /// </summary>
        public List<string> GetSelectedPrivilegeNames()
        {
            return _privilegeCheckBoxes
                .Where(kvp => kvp.Value.Checked)
                .Select(kvp => kvp.Key)
                .ToList();
        }

        /// <summary>
        /// Gets all selected columns from all privileges
        /// </summary>
        public List<string> GetSelectedColumns()
        {
            var allColumns = new List<string>();

            foreach (var kvp in _columnCheckBoxes)
            {
                if (kvp.Value.Visible)
                {
                    allColumns.AddRange(kvp.Value.CheckedItems.Cast<string>());
                }
            }

            return allColumns.Distinct().ToList();
        }

        /// <summary>
        /// Returns whether "With Grant Option" is checked
        /// </summary>
        public bool GetWithGrantOption()
        {
            return chkWithGrantOption.Checked;
        }

        /// <summary>
        /// Gets the list of privileges that should have WITH GRANT OPTION
        /// </summary>
        public List<string> GetGrantOptionPrivileges()
        {
            if (!chkWithGrantOption.Checked)
                return new List<string>();

            return chkGrantOptionPrivileges.CheckedItems.Cast<string>().ToList();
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
            foreach (var kvp in _privilegeCheckBoxes)
            {
                kvp.Value.Checked = false;
            }

            foreach (var kvp in _columnCheckBoxes)
            {
                for (int i = 0; i < kvp.Value.Items.Count; i++)
                {
                    kvp.Value.SetItemChecked(i, false);
                }
            }

            chkWithGrantOption.Checked = false;
            chkGrantOptionPrivileges.Items.Clear();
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
                lblCurrentPrivilegesValue.Text = "❌ No privileges granted to this object yet.";
                lblCurrentPrivilegesValue.ForeColor = Color.Gray;
            }
            else
            {
                var privText = string.Join("\n✓ ", grantedPrivileges);
                lblCurrentPrivilegesValue.Text = $"✓ {privText}";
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
            }
        }

        private void ChkWithGrantOption_CheckedChanged(object? sender, EventArgs e)
        {
            // Show/hide the grant option privileges selection
            bool isChecked = chkWithGrantOption.Checked;
            chkGrantOptionPrivileges.Visible = isChecked;

            System.Diagnostics.Debug.WriteLine($"[ChkWithGrantOption_CheckedChanged] Grant option {(isChecked ? "enabled" : "disabled")}");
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