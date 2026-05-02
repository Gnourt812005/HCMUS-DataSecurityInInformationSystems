using System.ComponentModel;
using HospitalEmployee = oracle_winform.Models.Employee.Employee;
using HospitalPatient = oracle_winform.Models.Patient.Patient;
using oracle_winform.Services;

namespace oracle_winform.Forms.HospitalUser
{
    public class HospitalUserForm : Form
    {
        private readonly IUserService _userService;
        private readonly BindingSource _patientBindingSource = new();
        private readonly BindingSource _employeeBindingSource = new();
        private readonly BindingList<HospitalPatient> _patients = new();
        private readonly BindingList<HospitalEmployee> _employees = new();

        private TabControl tabControl = null!;
        private TextBox txtPatientSearch = null!;
        private TextBox txtEmployeeSearch = null!;
        private DataGridView dgvPatients = null!;
        private DataGridView dgvEmployees = null!;
        private Button btnPatientPrevious = null!;
        private Button btnPatientNext = null!;
        private Label lblPatientPageInfo = null!;
        private Button btnEmployeePrevious = null!;
        private Button btnEmployeeNext = null!;
        private Label lblEmployeePageInfo = null!;
        private Button btnPatientCreate = null!;
        private Button btnEmployeeCreate = null!;
        private Button btnEmployeeUpdateLabel = null!;

        private int _patientCurrentPage = 1;
        private int _patientTotalPages = 1;
        private int _employeeCurrentPage = 1;
        private int _employeeTotalPages = 1;

        public HospitalUserForm(IUserService userService)
        {
            _userService = userService;

            Text = "Hospital User Management";
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(1100, 700);
            ClientSize = new Size(1200, 760);

            tabControl = new TabControl { Dock = DockStyle.Fill };
            var tabPatients = new TabPage("Patient");
            var tabEmployees = new TabPage("Employee");
            tabControl.TabPages.Add(tabPatients);
            tabControl.TabPages.Add(tabEmployees);

            tabPatients.Controls.Add(BuildPatientTab());
            tabEmployees.Controls.Add(BuildEmployeeTab());

            Controls.Add(tabControl);
            Shown += HospitalUserForm_Shown;
        }

        private Control BuildPatientTab()
        {
            var root = new Panel { Dock = DockStyle.Fill, Padding = new Padding(16) };

            var header = new Panel { Dock = DockStyle.Top, Height = 56 };
            var lblTitle = new Label { Text = "Patient List", AutoSize = true, Font = new Font("Segoe UI", 12F, FontStyle.Bold), Location = new Point(0, 16) };

            var actions = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Padding = new Padding(0, 10, 0, 0)
            };

            txtPatientSearch = new TextBox { Width = 220 };
            var btnPatientSearch = new Button { Text = "Search", Width = 80 };
            btnPatientCreate = new Button { Text = "Create", Width = 90 };

            btnPatientSearch.Click += async (_, _) => await LoadPatientsAsync(resetPage: true);
            btnPatientCreate.Click += async (_, _) => await CreatePatientAsync();
            txtPatientSearch.KeyDown += async (_, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    await LoadPatientsAsync(resetPage: true);
                }
            };

            actions.Controls.AddRange(new Control[] { txtPatientSearch, btnPatientSearch, btnPatientCreate });
            header.Controls.Add(actions);
            header.Controls.Add(lblTitle);

            dgvPatients = CreatePatientGrid();
            dgvPatients.Dock = DockStyle.Fill;

            var footer = new Panel { Dock = DockStyle.Bottom, Height = 48 };
            btnPatientPrevious = new Button { Text = "< Previous", Width = 100, Location = new Point(360, 10) };
            lblPatientPageInfo = new Label { Text = "Page 1 / 1", AutoSize = false, TextAlign = ContentAlignment.MiddleCenter, Width = 150, Location = new Point(470, 14) };
            btnPatientNext = new Button { Text = "Next >", Width = 100, Location = new Point(630, 10) };

            btnPatientPrevious.Click += async (_, _) =>
            {
                if (_patientCurrentPage > 1)
                {
                    _patientCurrentPage--;
                    await LoadPatientsAsync();
                }
            };

            btnPatientNext.Click += async (_, _) =>
            {
                if (_patientCurrentPage < _patientTotalPages)
                {
                    _patientCurrentPage++;
                    await LoadPatientsAsync();
                }
            };

            footer.Controls.AddRange(new Control[] { btnPatientPrevious, lblPatientPageInfo, btnPatientNext });

            root.Controls.Add(dgvPatients);
            root.Controls.Add(footer);
            root.Controls.Add(header);
            return root;
        }

        private Control BuildEmployeeTab()
        {
            var root = new Panel { Dock = DockStyle.Fill, Padding = new Padding(16) };

            var header = new Panel { Dock = DockStyle.Top, Height = 56 };
            var lblTitle = new Label { Text = "Employee List", AutoSize = true, Font = new Font("Segoe UI", 12F, FontStyle.Bold), Location = new Point(0, 16) };

            var actions = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Padding = new Padding(0, 10, 0, 0)
            };

            txtEmployeeSearch = new TextBox { Width = 220 };
            var btnEmployeeSearch = new Button { Text = "Search", Width = 80 };
            btnEmployeeCreate = new Button { Text = "Create", Width = 90 };
            btnEmployeeUpdateLabel = new Button { Text = "Update Label", Width = 110 };

            btnEmployeeSearch.Click += async (_, _) => await LoadEmployeesAsync(resetPage: true);
            btnEmployeeCreate.Click += async (_, _) => await CreateEmployeeAsync();
            btnEmployeeUpdateLabel.Click += async (_, _) => await UpdateEmployeeLabelAsync();
            txtEmployeeSearch.KeyDown += async (_, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    await LoadEmployeesAsync(resetPage: true);
                }
            };

            actions.Controls.AddRange(new Control[] { txtEmployeeSearch, btnEmployeeSearch, btnEmployeeCreate, btnEmployeeUpdateLabel });
            header.Controls.Add(actions);
            header.Controls.Add(lblTitle);

            dgvEmployees = CreateEmployeeGrid();
            dgvEmployees.Dock = DockStyle.Fill;

            var footer = new Panel { Dock = DockStyle.Bottom, Height = 48 };
            btnEmployeePrevious = new Button { Text = "< Previous", Width = 100, Location = new Point(360, 10) };
            lblEmployeePageInfo = new Label { Text = "Page 1 / 1", AutoSize = false, TextAlign = ContentAlignment.MiddleCenter, Width = 150, Location = new Point(470, 14) };
            btnEmployeeNext = new Button { Text = "Next >", Width = 100, Location = new Point(630, 10) };

            btnEmployeePrevious.Click += async (_, _) =>
            {
                if (_employeeCurrentPage > 1)
                {
                    _employeeCurrentPage--;
                    await LoadEmployeesAsync();
                }
            };

            btnEmployeeNext.Click += async (_, _) =>
            {
                if (_employeeCurrentPage < _employeeTotalPages)
                {
                    _employeeCurrentPage++;
                    await LoadEmployeesAsync();
                }
            };

            footer.Controls.AddRange(new Control[] { btnEmployeePrevious, lblEmployeePageInfo, btnEmployeeNext });

            root.Controls.Add(dgvEmployees);
            root.Controls.Add(footer);
            root.Controls.Add(header);
            return root;
        }

        private DataGridView CreatePatientGrid()
        {
            var grid = new DataGridView
            {
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoGenerateColumns = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                MultiSelect = false,
                ReadOnly = true,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };

            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(HospitalPatient.MaBn), HeaderText = "Mã BN", Width = 80 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(HospitalPatient.TenBn), HeaderText = "Tên bệnh nhân", Width = 260 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(HospitalPatient.Phai), HeaderText = "Phái", Width = 100 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(HospitalPatient.NgaySinh), HeaderText = "Ngày sinh", Width = 140, DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" } });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(HospitalPatient.Cccd), HeaderText = "CCCD", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });

            _patientBindingSource.DataSource = _patients;
            grid.DataSource = _patientBindingSource;
            return grid;
        }

        private DataGridView CreateEmployeeGrid()
        {
            var grid = new DataGridView
            {
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoGenerateColumns = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                MultiSelect = false,
                ReadOnly = true,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };

            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(HospitalEmployee.MaNv), HeaderText = "Mã NV", Width = 80 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(HospitalEmployee.HoTen), HeaderText = "Họ tên", Width = 220 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(HospitalEmployee.Phai), HeaderText = "Phái", Width = 90 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(HospitalEmployee.NgaySinh), HeaderText = "Ngày sinh", Width = 120, DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" } });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(HospitalEmployee.Cccd), HeaderText = "CCCD", Width = 130 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(HospitalEmployee.VaiTro), HeaderText = "Vai trò", Width = 130 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(HospitalEmployee.ChuyenKhoa), HeaderText = "Chuyên khoa", Width = 130 });
            
            // Custom columns with mapping display
            var chucVuCol = new DataGridViewTextBoxColumn { DataPropertyName = nameof(HospitalEmployee.ChucVu), HeaderText = "Chức vụ", Width = 90 };
            var maKhoaCol = new DataGridViewTextBoxColumn { DataPropertyName = nameof(HospitalEmployee.MaKhoa), HeaderText = "Mã khoa", Width = 90 };
            var chiNhanhCol = new DataGridViewTextBoxColumn { DataPropertyName = nameof(HospitalEmployee.MaChiNhanh), HeaderText = "Chi nhánh", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill };
            
            grid.Columns.Add(chucVuCol);
            grid.Columns.Add(maKhoaCol);
            grid.Columns.Add(chiNhanhCol);
            
            // Add cell formatting event
            grid.CellFormatting += (s, e) =>
            {
                if (e.ColumnIndex == chucVuCol.Index && e.Value != null)
                {
                    e.Value = HospitalUserMappings.GetChucVuDisplay(e.Value.ToString());
                    e.FormattingApplied = true;
                }
                else if (e.ColumnIndex == maKhoaCol.Index && e.Value != null)
                {
                    e.Value = HospitalUserMappings.GetMaKhoaDisplay(e.Value.ToString());
                    e.FormattingApplied = true;
                }
                else if (e.ColumnIndex == chiNhanhCol.Index && e.Value != null)
                {
                    e.Value = HospitalUserMappings.GetChiNhanhDisplay(e.Value.ToString());
                    e.FormattingApplied = true;
                }
            };

            _employeeBindingSource.DataSource = _employees;
            grid.DataSource = _employeeBindingSource;
            return grid;
        }

        private async void HospitalUserForm_Shown(object? sender, EventArgs e)
        {
            await LoadPatientsAsync(resetPage: true);
            await LoadEmployeesAsync(resetPage: true);
        }

        private async Task LoadPatientsAsync(bool resetPage = false)
        {
            if (resetPage)
            {
                _patientCurrentPage = 1;
            }

            var result = await _userService.GetHospitalPatientAsync(
                search: string.IsNullOrWhiteSpace(txtPatientSearch.Text) ? null : txtPatientSearch.Text,
                page: _patientCurrentPage,
                pageSize: 20);

            _patients.Clear();
            foreach (var item in result.Items)
            {
                _patients.Add(item);
            }

            _patientTotalPages = Math.Max(1, result.Pagination.TotalPages);
            _patientCurrentPage = Math.Min(_patientCurrentPage, _patientTotalPages);
            lblPatientPageInfo.Text = $"Page {_patientCurrentPage} / {_patientTotalPages}";
            btnPatientPrevious.Enabled = _patientCurrentPage > 1;
            btnPatientNext.Enabled = _patientCurrentPage < _patientTotalPages;
            _patientBindingSource.ResetBindings(false);
        }

        private async Task LoadEmployeesAsync(bool resetPage = false)
        {
            if (resetPage)
            {
                _employeeCurrentPage = 1;
            }

            var result = await _userService.GetHospitalEmployeeAsync(
                search: string.IsNullOrWhiteSpace(txtEmployeeSearch.Text) ? null : txtEmployeeSearch.Text,
                page: _employeeCurrentPage,
                pageSize: 20);

            _employees.Clear();
            foreach (var item in result.Items)
            {
                _employees.Add(item);
            }

            _employeeTotalPages = Math.Max(1, result.Pagination.TotalPages);
            _employeeCurrentPage = Math.Min(_employeeCurrentPage, _employeeTotalPages);
            lblEmployeePageInfo.Text = $"Page {_employeeCurrentPage} / {_employeeTotalPages}";
            btnEmployeePrevious.Enabled = _employeeCurrentPage > 1;
            btnEmployeeNext.Enabled = _employeeCurrentPage < _employeeTotalPages;
            _employeeBindingSource.ResetBindings(false);
        }

        private async Task CreatePatientAsync()
        {
            using var dialog = new HospitalPatientCreateDialog();
            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(dialog.Username) || string.IsNullOrWhiteSpace(dialog.Password))
            {
                MessageBox.Show("Username and password are required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            await _userService.CreateHospitalUserAsync(dialog.Username, dialog.Password, 3);
            await LoadPatientsAsync(resetPage: true);
        }

        private async Task CreateEmployeeAsync()
        {
            using var dialog = new HospitalEmployeeCreateDialog();
            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(dialog.Username) || string.IsNullOrWhiteSpace(dialog.Password))
            {
                MessageBox.Show("Username and password are required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            await _userService.CreateHospitalUserAsync(dialog.Username, dialog.Password, dialog.Role);
            await LoadEmployeesAsync(resetPage: true);
        }

        private async Task UpdateEmployeeLabelAsync()
        {
            if (dgvEmployees.CurrentRow?.DataBoundItem is not HospitalEmployee employee)
            {
                MessageBox.Show("Please select an employee first.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var dialog = new UpdateLabelDialog(employee.Cccd, employee.ChucVu, employee.MaKhoa, employee.MaChiNhanh);
            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            // Convert string codes to enums
            if (Enum.TryParse<oracle_winform.Models.Employee.ChucVu>(dialog.ChucVu, out var chucVu) &&
                Enum.TryParse<oracle_winform.Models.Employee.MaKhoa>(dialog.MaKhoa, out var maKhoa) &&
                Enum.TryParse<oracle_winform.Models.Employee.ChiNhanh>(dialog.ChiNhanh, out var chiNhanh))
            {
                await _userService.UpdateLabel(dialog.Username, chucVu, maKhoa, chiNhanh);
                await LoadEmployeesAsync();
            }
            else
            {
                MessageBox.Show("Invalid values selected.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}