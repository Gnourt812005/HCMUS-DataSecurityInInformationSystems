using oracle_winform.Services.Audit;

namespace oracle_winform.Forms.Audit
{
    public partial class AuditView : Form
    {
        private readonly IAuditOptionService _auditService;
        private readonly BindingSource _auditOptBindingSource = new();
        private readonly BindingSource _auditTrailBindingSource = new();
        private readonly BindingSource _fgaAuditBindingSource = new();
        private int _currentPageOpts = 1;
        private int _currentPageTrail = 1;
        private int _currentPageFga = 1;
        private int _totalPagesOpts = 1;
        private int _totalPagesTrail = 1;
        private int _totalPagesFga = 1;
        private const int PageSize = 20;

        public AuditView(IAuditOptionService auditService)
        {
            _auditService = auditService;
            InitializeComponent();

            // Bind data sources to DataGridViews
            _auditOptBindingSource.DataSource = new List<dynamic>();
            _auditTrailBindingSource.DataSource = new List<dynamic>();
            _fgaAuditBindingSource.DataSource = new List<dynamic>();

            dgvAuditOpts.DataSource = _auditOptBindingSource;
            dgvAuditTrail.DataSource = _auditTrailBindingSource;
            dgvFGAAudit.DataSource = _fgaAuditBindingSource;

            Shown += AuditView_Shown;
            tabControl.SelectedIndexChanged += TabControl_SelectedIndexChanged;
        }

        private async void AuditView_Shown(object? sender, EventArgs e)
        {
            await LoadAuditOptsAsync();
        }

        private async void TabControl_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (tabControl.SelectedTab == tabAuditTrail && _currentPageTrail == 1)
            {
                await LoadAuditTrailAsync();
            }
            else if (tabControl.SelectedTab == tabFGAAudit && _currentPageFga == 1)
            {
                await LoadFGAAuditTrailAsync();
            }
            UpdatePageInfo();
        }

        private async Task LoadAuditOptsAsync()
        {
            try
            {
                var result = await _auditService.GetAuditOptsWithPaginationAsync(_currentPageOpts, PageSize);
                _auditOptBindingSource.DataSource = result.Items;
                _auditOptBindingSource.ResetBindings(false);
                
                _totalPagesOpts = result.Pagination.TotalPages;
                UpdatePageInfo();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading audit options: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadAuditTrailAsync()
        {
            try
            {
                var result = await _auditService.GetAuditTrailWithPaginationAsync(_currentPageTrail, PageSize);
                _auditTrailBindingSource.DataSource = result.Items;
                _auditTrailBindingSource.ResetBindings(false);
                
                _totalPagesTrail = result.Pagination.TotalPages;
                UpdatePageInfo();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading audit trail: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadFGAAuditTrailAsync()
        {
            try
            {
                var result = await _auditService.GetFGAAuditTrailWithPaginationAsync(_currentPageFga, PageSize);
                _fgaAuditBindingSource.DataSource = result.Items;
                _fgaAuditBindingSource.ResetBindings(false);

                _totalPagesFga = result.Pagination.TotalPages;
                UpdatePageInfo();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading FGA audit trail: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnPreviousPage_Click(object? sender, EventArgs e)
        {
            if (tabControl.SelectedTab == tabAuditOptions && _currentPageOpts > 1)
            {
                _currentPageOpts--;
                await LoadAuditOptsAsync();
            }
            else if (tabControl.SelectedTab == tabAuditTrail && _currentPageTrail > 1)
            {
                _currentPageTrail--;
                await LoadAuditTrailAsync();
            }
            else if (tabControl.SelectedTab == tabFGAAudit && _currentPageFga > 1)
            {
                _currentPageFga--;
                await LoadFGAAuditTrailAsync();
            }
        }

        private async void BtnNextPage_Click(object? sender, EventArgs e)
        {
            if (tabControl.SelectedTab == tabAuditOptions && _currentPageOpts < _totalPagesOpts)
            {
                _currentPageOpts++;
                await LoadAuditOptsAsync();
            }
            else if (tabControl.SelectedTab == tabAuditTrail && _currentPageTrail < _totalPagesTrail)
            {
                _currentPageTrail++;
                await LoadAuditTrailAsync();
            }
            else if (tabControl.SelectedTab == tabFGAAudit && _currentPageFga < _totalPagesFga)
            {
                _currentPageFga++;
                await LoadFGAAuditTrailAsync();
            }
        }

        private void UpdatePageInfo()
        {
            int currentPage = tabControl.SelectedTab switch
            {
                var tab when tab == tabAuditOptions => _currentPageOpts,
                var tab when tab == tabAuditTrail => _currentPageTrail,
                var tab when tab == tabFGAAudit => _currentPageFga,
                _ => 1
            };

            int totalPages = tabControl.SelectedTab switch
            {
                var tab when tab == tabAuditOptions => _totalPagesOpts,
                var tab when tab == tabAuditTrail => _totalPagesTrail,
                var tab when tab == tabFGAAudit => _totalPagesFga,
                _ => 1
            };

            lblPageInfo.Text = $"Page {currentPage} / {totalPages}";
            btnPreviousPage.Enabled = currentPage > 1;
            btnNextPage.Enabled = currentPage < totalPages;
        }

        private void BtnClose_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}
