using oracle_winform.Models;
using oracle_winform.Types;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Collections.Specialized;

namespace oracle_winform.Components
{
    public partial class SystemPrivilegePanel : UserControl
    {
        private CheckedListBox chkSystemPrivileges;
        private Label lblTitle;
        private CheckBox chkWithAdminOption;
        private Panel pnlWithAdmin;
        private Button btnSave;

        private ObservableCollection<SystemPrivilegeItem> _systemPrivileges = new();

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public ObservableCollection<SystemPrivilegeItem> SystemPrivileges
        {
            get => _systemPrivileges;
            set
            {
                // Unsubscribe from old collection
                if (_systemPrivileges != null)
                {
                    _systemPrivileges.CollectionChanged -= OnSystemPrivilegesChanged;
                }

                _systemPrivileges = value;

                // Subscribe to new collection
                if (_systemPrivileges != null)
                {
                    _systemPrivileges.CollectionChanged += OnSystemPrivilegesChanged;
                    RefreshPrivilegesList();
                }
            }
        }

        public event EventHandler<SystemPrivilegeItem>? PrivilegeCheckedChanged;
        public event EventHandler? SaveRequested;

        public SystemPrivilegePanel()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.lblTitle = new Label();
            this.chkSystemPrivileges = new CheckedListBox();
            this.pnlWithAdmin = new Panel();
            this.chkWithAdminOption = new CheckBox();
            this.btnSave = new Button();

            this.SuspendLayout();

            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.lblTitle.Location = new Point(10, 10);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new Size(150, 21);
            this.lblTitle.Text = "System Privileges";

            // 
            // chkSystemPrivileges
            // 
            this.chkSystemPrivileges.CheckOnClick = true;
            this.chkSystemPrivileges.Location = new Point(10, 40);
            this.chkSystemPrivileges.Name = "chkSystemPrivileges";
            this.chkSystemPrivileges.Size = new Size(450, 250);
            this.chkSystemPrivileges.ItemCheck += ChkSystemPrivileges_ItemCheck;

            // 
            // pnlWithAdmin
            // 
            this.pnlWithAdmin.BorderStyle = BorderStyle.FixedSingle;
            this.pnlWithAdmin.Location = new Point(470, 40);
            this.pnlWithAdmin.Name = "pnlWithAdmin";
            this.pnlWithAdmin.Size = new Size(200, 250);
            this.pnlWithAdmin.Controls.Add(this.chkWithAdminOption);

            // 
            // chkWithAdminOption
            // 
            this.chkWithAdminOption.AutoSize = true;
            this.chkWithAdminOption.Location = new Point(10, 10);
            this.chkWithAdminOption.Name = "chkWithAdminOption";
            this.chkWithAdminOption.Text = "With Admin Option";
            this.chkWithAdminOption.Size = new Size(180, 19);

            // 
            // btnSave
            // 
            this.btnSave.BackColor = Color.FromArgb(13, 110, 253);
            this.btnSave.FlatStyle = FlatStyle.Flat;
            this.btnSave.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnSave.ForeColor = Color.White;
            this.btnSave.Location = new Point(10, 300);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new Size(660, 40);
            this.btnSave.Text = "Save System Privileges";
            this.btnSave.Click += BtnSave_Click;

            // 
            // SystemPrivilegePanel
            // 
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.chkSystemPrivileges);
            this.Controls.Add(this.pnlWithAdmin);
            this.Controls.Add(this.btnSave);
            this.Name = "SystemPrivilegePanel";
            this.Size = new Size(680, 350);

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void OnSystemPrivilegesChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            RefreshPrivilegesList();
        }

        private void SetupBindings()
        {
            // Initial refresh - will be called when collection is assigned
            RefreshPrivilegesList();
        }

        private void RefreshPrivilegesList()
        {
            if (chkSystemPrivileges.InvokeRequired)
            {
                chkSystemPrivileges.Invoke(() => RefreshPrivilegesList());
                return;
            }

            chkSystemPrivileges.Items.Clear();
            
            foreach (var priv in SystemPrivileges)
            {
                // ? Add the Name string, not the entire object
                chkSystemPrivileges.Items.Add(priv.Name, priv.IsGranted);
            }
            
            System.Diagnostics.Debug.WriteLine($"[SystemPrivilegePanel] Loaded {SystemPrivileges.Count} system privileges");
        }

        private void ChkSystemPrivileges_ItemCheck(object? sender, ItemCheckEventArgs e)
        {
            if (e.Index >= 0 && e.Index < chkSystemPrivileges.Items.Count)
            {
                // ? Get the privilege name from the CheckedListBox item
                string privilegeName = chkSystemPrivileges.Items[e.Index].ToString() ?? string.Empty;
                
                // Find the corresponding SystemPrivilegeItem
                var privilege = SystemPrivileges.FirstOrDefault(p => p.Name == privilegeName);
                
                if (privilege != null)
                {
                    privilege.IsGranted = (e.NewValue == CheckState.Checked);
                    PrivilegeCheckedChanged?.Invoke(this, privilege);
                    
                    System.Diagnostics.Debug.WriteLine($"[SystemPrivilegePanel] {privilegeName} = {privilege.IsGranted}");
                }
            }
        }

        public List<SystemPrivilegeItem> GetCheckedPrivileges()
        {
            return SystemPrivileges.Where(p => p.IsGranted).ToList();
        }

        public bool GetWithAdminOption()
        {
            return chkWithAdminOption.Checked;
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            SaveRequested?.Invoke(this, EventArgs.Empty);
        }
    }
}


