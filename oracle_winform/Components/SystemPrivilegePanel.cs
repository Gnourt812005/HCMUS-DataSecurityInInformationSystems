using oracle_winform.Models;
using oracle_winform.Types;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Collections.Specialized;

namespace oracle_winform.Components
{
    public partial class SystemPrivilegePanel : UserControl
    {
        private ObservableCollection<SystemPrivilegeItem> _systemPrivileges = new();

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public ObservableCollection<SystemPrivilegeItem> SystemPrivileges
        {
            get => _systemPrivileges;
            set
            {
                if (_systemPrivileges != null)
                {
                    _systemPrivileges.CollectionChanged -= OnSystemPrivilegesChanged;
                }

                _systemPrivileges = value;

                if (_systemPrivileges != null)
                {
                    _systemPrivileges.CollectionChanged += OnSystemPrivilegesChanged;
                    RefreshPrivilegesList();
                }
            }
        }

        public event EventHandler<SystemPrivilegeItem>? PrivilegeCheckedChanged;
        public event EventHandler? GrantRequested;
        public event EventHandler? RevokeRequested;
        public event EventHandler? NextPageRequested;
        public event EventHandler? PreviousPageRequested;

        public SystemPrivilegePanel()
        {
            InitializeComponent();
        }

        private void OnSystemPrivilegesChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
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
                //chkSystemPrivileges.Items.Add(priv.Name, priv.IsGranted);
                chkSystemPrivileges.Items.Add(priv.Name, false);
            }

            UpdateAdminOptionPrivilegesList();
            System.Diagnostics.Debug.WriteLine($"[SystemPrivilegePanel] Loaded {SystemPrivileges.Count} system privileges");
        }

        private void ChkSystemPrivileges_ItemCheck(object? sender, ItemCheckEventArgs e)
        {
            if (e.Index >= 0 && e.Index < chkSystemPrivileges.Items.Count)
            {
                string privilegeName = chkSystemPrivileges.Items[e.Index].ToString() ?? string.Empty;

                var privilege = SystemPrivileges.FirstOrDefault(p => p.Name == privilegeName);

                if (privilege != null)
                {
                    privilege.IsGranted = (e.NewValue == CheckState.Checked);
                    PrivilegeCheckedChanged?.Invoke(this, privilege);

                    System.Diagnostics.Debug.WriteLine($"[SystemPrivilegePanel] {privilegeName} = {privilege.IsGranted}");
                }
            }

            UpdateAdminOptionPrivilegesList();
        }

        private void GrantBtn_Click(object sender, EventArgs e)
        {
            GrantRequested?.Invoke(this, EventArgs.Empty);
        }

        private void RevokeBtn_Click(object sender, EventArgs e)
        {
            RevokeRequested?.Invoke(this, EventArgs.Empty);
        }

        private void BtnPrevPage_Click(object? sender, EventArgs e)
        {
            PreviousPageRequested?.Invoke(this, EventArgs.Empty);
        }

        private void BtnNextPage_Click(object? sender, EventArgs e)
        {
            NextPageRequested?.Invoke(this, EventArgs.Empty);
        }

        private void chkWithAdminOption_CheckedChanged(object sender, EventArgs e)
        {
            bool isChecked = chkWithAdminOption.Checked;
            chkAdminOptionPrivileges.Visible = isChecked;

            UpdateAdminOptionPrivilegesList();
        }

        private void UpdateAdminOptionPrivilegesList()
        {
            if (chkAdminOptionPrivileges.InvokeRequired)
            {
                chkAdminOptionPrivileges.Invoke(() => UpdateAdminOptionPrivilegesList());
                return;
            }

            // Lưu lại những item đang được check để giữ lựa chọn của user
            var previouslyChecked = chkAdminOptionPrivileges.CheckedItems
                .Cast<string>()
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            chkAdminOptionPrivileges.Items.Clear();

            if (!chkWithAdminOption.Checked)
            {
                chkAdminOptionPrivileges.Enabled = false;
                return;
            }

            // Thêm tất cả system privilege đang được chọn (IsGranted == true)
            foreach (var priv in SystemPrivileges.Where(p => p.IsGranted))
            {
                bool isChecked = previouslyChecked.Contains(priv.Name) || priv.WithAdmin;
                chkAdminOptionPrivileges.Items.Add(priv.Name, isChecked);
            }

            chkAdminOptionPrivileges.Enabled = chkAdminOptionPrivileges.Items.Count > 0;
        }

        // ==================== PUBLIC API ====================

        /// <summary>
        /// ✅ NEW: Gets the list of checked system privileges
        /// </summary>
        public List<SystemPrivilegeItem> GetCheckedPrivileges()
        {
            return SystemPrivileges.Where(p => p.IsGranted).ToList();
        }

        /// <summary>
        /// ✅ NEW: Gets whether "With Admin Option" is checked
        /// </summary>
        public bool GetWithAdminOption()
        {
            return chkWithAdminOption.Checked;
        }

        /// <summary>
        /// ✅ NEW: Sets the check state for specific privileges
        /// </summary>
        public void SetCheckedPrivileges(List<string> privilegeNames)
        {
            foreach (var priv in SystemPrivileges)
            {
                priv.IsGranted = privilegeNames.Contains(priv.Name);
            }
            RefreshPrivilegesList();
        }

        /// <summary>
        /// ✅ NEW: Clears all selections
        /// </summary>
        public void ClearSelections()
        {
            for (int i = 0; i < chkSystemPrivileges.Items.Count; i++)
            {
                chkSystemPrivileges.SetItemChecked(i, false);
            }
            chkWithAdminOption.Checked = false;
        }

        public List<string> GetAdminOptionPrivileges()
        {
            if (!chkWithAdminOption.Checked)
                return new List<string>();

            return chkAdminOptionPrivileges.CheckedItems.Cast<string>().ToList();
        }

        public void SetCurrentGrantedSystemPrivileges(List<string> grantedSystemPrivileges)
        {
            if (lblCurrentSysPrivilegesValue.InvokeRequired)
            {
                lblCurrentSysPrivilegesValue.Invoke(() => SetCurrentGrantedSystemPrivileges(grantedSystemPrivileges));
                return;
            }

            if (grantedSystemPrivileges == null || grantedSystemPrivileges.Count == 0)
            {
                lblCurrentSysPrivilegesValue.Text = "No system privileges granted to this role yet.";
                lblCurrentSysPrivilegesValue.ForeColor = Color.Gray;
                return;
            }

            var privText = string.Join("\n✓ ", grantedSystemPrivileges);
            lblCurrentSysPrivilegesValue.Text = $"✓ {privText}";
            lblCurrentSysPrivilegesValue.ForeColor = Color.FromArgb(0, 100, 0);

            System.Diagnostics.Debug.WriteLine($"[SystemPrivilegePanel] Updated current system privileges: {grantedSystemPrivileges.Count} entries");
        }

        public void ClearCurrentGrantedSystemPrivileges()
        {
            lblCurrentSysPrivilegesValue.Text = "";
            lblCurrentSysPrivilegesValue.ForeColor = Color.Gray;
        }

        public void UpdatePaginationInfo(int currentPage, int totalPages)
        {
            if (lblPageInfo.InvokeRequired)
            {
                lblPageInfo.Invoke(() => UpdatePaginationInfo(currentPage, totalPages));
                return;
            }

            lblPageInfo.Text = $"Page {currentPage} / {totalPages}";
            btnPrevPage.Enabled = currentPage > 1;
            btnNextPage.Enabled = currentPage < totalPages;
        }
    }
}


