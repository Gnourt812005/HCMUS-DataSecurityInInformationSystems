using oracle_winform.Models;
using oracle_winform.Types;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Collections.Specialized;

namespace oracle_winform.Components
{
    public partial class PrivilegeManagementPanel : UserControl
    {
        private Panel pnlLeft;
        private Panel pnlRight;
        private Label lblObjects;
        private ComboBox cboObjectType;
        private CheckBox chkShowSystemObjects;
        private TextBox txtSearch;
        private Button btnSearch;
        private ListBox lstObjects;
        private Button btnPrevious;
        private Button btnNext;
        private Label lblPageInfo;
        
        private Label lblPrivileges;
        private CheckedListBox chkPrivileges;
        private Label lblColumns;
        private CheckedListBox chkColumns;
        private CheckBox chkWithGrantOption;
        private Button btnGrant;
        private Button btnRevoke;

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

        private void InitializeComponent()
        {
            this.pnlLeft = new Panel();
            this.pnlRight = new Panel();
            this.lblObjects = new Label();
            this.cboObjectType = new ComboBox();
            this.chkShowSystemObjects = new CheckBox();
            this.txtSearch = new TextBox();
            this.btnSearch = new Button();
            this.lstObjects = new ListBox();
            this.btnPrevious = new Button();
            this.btnNext = new Button();
            this.lblPageInfo = new Label();
            
            this.lblPrivileges = new Label();
            this.chkPrivileges = new CheckedListBox();
            this.lblColumns = new Label();
            this.chkColumns = new CheckedListBox();
            this.chkWithGrantOption = new CheckBox();
            this.btnGrant = new Button();
            this.btnRevoke = new Button();

            this.SuspendLayout();

            // 
            // pnlLeft (Left side - Objects)
            // 
            this.pnlLeft.BorderStyle = BorderStyle.FixedSingle;
            this.pnlLeft.Location = new Point(0, 0);
            this.pnlLeft.Size = new Size(300, 550);
            this.pnlLeft.Padding = new Padding(10);
            
            // 
            // lblObjects
            // 
            this.lblObjects.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblObjects.Location = new Point(10, 10);
            this.lblObjects.Size = new Size(280, 20);
            this.lblObjects.Text = "Database Objects";

            // 
            // cboObjectType
            // 
            this.cboObjectType.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboObjectType.Location = new Point(10, 35);
            this.cboObjectType.Size = new Size(200, 23);
            this.cboObjectType.SelectedIndexChanged += CboObjectType_SelectedIndexChanged;

            // 
            // chkShowSystemObjects
            // 
            this.chkShowSystemObjects.Location = new Point(220, 35);
            this.chkShowSystemObjects.Size = new Size(70, 23);
            this.chkShowSystemObjects.Text = "System";
            this.chkShowSystemObjects.CheckedChanged += ChkShowSystemObjects_CheckedChanged;

            // 
            // txtSearch
            // 
            this.txtSearch.Location = new Point(10, 65);
            this.txtSearch.Size = new Size(200, 23);
            this.txtSearch.PlaceholderText = "Search...";
            this.txtSearch.KeyDown += TxtSearch_KeyDown;

            // 
            // btnSearch
            // 
            this.btnSearch.Location = new Point(220, 65);
            this.btnSearch.Size = new Size(70, 23);
            this.btnSearch.Text = "";
            this.btnSearch.Click += BtnSearch_Click;

            // 
            // lstObjects
            // 
            this.lstObjects.Location = new Point(10, 95);
            this.lstObjects.Size = new Size(280, 380);
            this.lstObjects.SelectedIndexChanged += LstObjects_SelectedIndexChanged;

            // 
            // btnPrevious
            // 
            this.btnPrevious.Location = new Point(10, 485);
            this.btnPrevious.Size = new Size(60, 25);
            this.btnPrevious.Text = "?";
            this.btnPrevious.Click += BtnPrevious_Click;

            // 
            // lblPageInfo
            // 
            this.lblPageInfo.Location = new Point(80, 485);
            this.lblPageInfo.Size = new Size(140, 25);
            this.lblPageInfo.TextAlign = ContentAlignment.MiddleCenter;
            this.lblPageInfo.Text = "Page 1 / 1";

            // 
            // btnNext
            // 
            this.btnNext.Location = new Point(230, 485);
            this.btnNext.Size = new Size(60, 25);
            this.btnNext.Text = "?";
            this.btnNext.Click += BtnNext_Click;

            // Add controls to left panel
            this.pnlLeft.Controls.AddRange(new Control[]
            {
                lblObjects, cboObjectType, chkShowSystemObjects,
                txtSearch, btnSearch, lstObjects,
                btnPrevious, lblPageInfo, btnNext
            });

            // 
            // pnlRight (Right side - Privileges)
            // 
            this.pnlRight.BorderStyle = BorderStyle.FixedSingle;
            this.pnlRight.Location = new Point(310, 0);
            this.pnlRight.Size = new Size(540, 550);
            this.pnlRight.Padding = new Padding(10);

            // 
            // lblPrivileges
            // 
            this.lblPrivileges.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblPrivileges.Location = new Point(10, 10);
            this.lblPrivileges.Size = new Size(250, 20);
            this.lblPrivileges.Text = "Object-Level Privileges";

            // 
            // chkPrivileges
            // 
            this.chkPrivileges.CheckOnClick = true;
            this.chkPrivileges.Location = new Point(10, 35);
            this.chkPrivileges.Size = new Size(250, 200);
            this.chkPrivileges.ItemCheck += ChkPrivileges_ItemCheck;

            // 
            // lblColumns
            // 
            this.lblColumns.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblColumns.Location = new Point(270, 10);
            this.lblColumns.Size = new Size(260, 20);
            this.lblColumns.Text = "Column-Level (SELECT/INSERT/UPDATE)";

            // 
            // chkColumns
            // 
            this.chkColumns.CheckOnClick = true;
            this.chkColumns.Location = new Point(270, 35);
            this.chkColumns.Size = new Size(260, 200);
            this.chkColumns.Enabled = false; 
            this.chkColumns.BackColor = Color.White;
            
            System.Diagnostics.Debug.WriteLine($"[PrivilegeManagementPanel] chkColumns initialized at {this.chkColumns.Location}, size {this.chkColumns.Size}, enabled: {this.chkColumns.Enabled}");

            // 
            // chkWithGrantOption
            // 
            this.chkWithGrantOption.Location = new Point(10, 250);
            this.chkWithGrantOption.Size = new Size(250, 23);
            this.chkWithGrantOption.Text = "With Grant Option";

            // 
            // btnGrant
            // 
            this.btnGrant.BackColor = Color.FromArgb(13, 110, 253);
            this.btnGrant.FlatStyle = FlatStyle.Flat;
            this.btnGrant.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnGrant.ForeColor = Color.White;
            this.btnGrant.Location = new Point(10, 500);
            this.btnGrant.Size = new Size(250, 35);
            this.btnGrant.Text = "Grant Privileges";
            this.btnGrant.Click += BtnGrant_Click;

            // 
            // btnRevoke
            // 
            this.btnRevoke.BackColor = Color.FromArgb(220, 53, 69);
            this.btnRevoke.FlatStyle = FlatStyle.Flat;
            this.btnRevoke.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnRevoke.ForeColor = Color.White;
            this.btnRevoke.Location = new Point(280, 500);
            this.btnRevoke.Size = new Size(250, 35);
            this.btnRevoke.Text = "Revoke Privileges";
            this.btnRevoke.Click += BtnRevoke_Click;

            // Add controls to right panel
            this.pnlRight.Controls.AddRange(new Control[]
            {
                lblPrivileges, chkPrivileges,
                lblColumns, chkColumns,
                chkWithGrantOption,
                btnGrant, btnRevoke
            });

            // 
            // PrivilegeManagementPanel
            // 
            this.Controls.Add(this.pnlLeft);
            this.Controls.Add(this.pnlRight);
            this.Name = "PrivilegeManagementPanel";
            this.Size = new Size(860, 550);

            this.ResumeLayout(false);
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

        private void LstObjects_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (lstObjects.SelectedIndex >= 0 && lstObjects.SelectedIndex < DatabaseObjects.Count)
            {
                SelectedObject = DatabaseObjects[lstObjects.SelectedIndex];
            }
        }

        private void ChkPrivileges_ItemCheck(object? sender, ItemCheckEventArgs e)
        {
            if (e.Index >= 0 && e.Index < Privileges.Count)
            {
                var priv = Privileges[e.Index];
                priv.IsChecked = (e.NewValue == CheckState.Checked);

                // ? Update column enabled state based on privilege type
                this.BeginInvoke(() => UpdateColumnEnabledState());
            }
        }
        private void UpdateColumnEnabledState()
        {
            // Only enable columns if:
            // 1. A table/view is selected (has columns)
            // 2. AND at least one column-level privilege is checked
            var hasColumnLevelPriv = Privileges.Any(p => p.IsChecked && p.SupportsColumnLevel);
            
            if (chkColumns.Items.Count > 0)
            {
                chkColumns.Enabled = hasColumnLevelPriv;
                System.Diagnostics.Debug.WriteLine($"[PrivilegeManagementPanel] Columns enabled: {chkColumns.Enabled} (hasColumnLevelPriv: {hasColumnLevelPriv})");
            }
            else
            {
                chkColumns.Enabled = false;
            }
        }

        private void CboObjectType_SelectedIndexChanged(object? sender, EventArgs e)
        {
            ObjectTypeChanged?.Invoke(this, cboObjectType.SelectedItem?.ToString() ?? "All Types");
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

        public List<PrivilegeItem> GetCheckedPrivileges()
        {
            return Privileges.Where(p => p.IsChecked).ToList();
        }

        public List<string> GetCheckedColumns()
        {
            return chkColumns.CheckedItems.Cast<string>().ToList();
        }

        public bool GetWithGrantOption()
        {
            return chkWithGrantOption.Checked;
        }

        public string GetSearchText()
        {
            return txtSearch.Text;
        }

        public string GetSelectedObjectType()
        {
            return cboObjectType.SelectedItem?.ToString() ?? "All Types";
        }

        public bool GetShowSystemObjects()
        {
            return chkShowSystemObjects.Checked;
        }

        public void UpdatePaginationInfo(int currentPage, int totalPages)
        {
            if (lblPageInfo.InvokeRequired)
            {
                lblPageInfo.Invoke(() => UpdatePaginationInfo(currentPage, totalPages));
                return;
            }

            CurrentPage = currentPage;
            TotalPages = totalPages;
            lblPageInfo.Text = $"Page {currentPage} / {totalPages}";
            btnPrevious.Enabled = currentPage > 1;
            btnNext.Enabled = currentPage < totalPages;
        }

        public void UpdateColumns(ObservableCollection<ColumnItem> columns)
        {
            if (chkColumns.InvokeRequired)
            {
                chkColumns.Invoke(() => UpdateColumns(columns));
                return;
            }

            System.Diagnostics.Debug.WriteLine($"[PrivilegeManagementPanel] UpdateColumns called with {columns.Count} columns");
            
            chkColumns.Items.Clear();
            
            if (columns != null && columns.Count > 0)
            {
                foreach (var col in columns)
                {
                    chkColumns.Items.Add(col.Name);
                }
                
                UpdateColumnEnabledState();
                
                System.Diagnostics.Debug.WriteLine($"[PrivilegeManagementPanel] Columns loaded, count: {columns.Count}");
            }
            else
            {
                chkColumns.Enabled = false;
            }
        }
    }
}

