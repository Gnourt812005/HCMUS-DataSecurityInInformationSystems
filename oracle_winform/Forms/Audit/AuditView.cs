using oracle_winform.Services.Audit;

namespace oracle_winform.Forms.Audit
{
    public partial class AuditView : Form
    {
        private readonly IAuditOptionService _auditService;
        private readonly BindingSource _auditOptBindingSource = new();
        private readonly BindingSource _auditTrailBindingSource = new();
        private int _currentPageOpts = 1;
        private int _currentPageTrail = 1;
        private int _totalPagesOpts = 1;
        private int _totalPagesTrail = 1;
        private const int PageSize = 20;

        public AuditView(IAuditOptionService auditService)
        {
            _auditService = auditService;
            InitializeComponent();

            // Bind data sources to DataGridViews
            _auditOptBindingSource.DataSource = new List<dynamic>();
            _auditTrailBindingSource.DataSource = new List<dynamic>();

            dgvAuditOpts.DataSource = _auditOptBindingSource;
            dgvAuditTrail.DataSource = _auditTrailBindingSource;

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
        }

        private void UpdatePageInfo()
        {
            int currentPage = tabControl.SelectedTab == tabAuditOptions ? _currentPageOpts : _currentPageTrail;
            int totalPages = tabControl.SelectedTab == tabAuditOptions ? _totalPagesOpts : _totalPagesTrail;
            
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
