namespace oracle_winform.Forms.HospitalUser
{
    public class UpdateLabelDialog : Form
    {
        private readonly TextBox txtUsername;
        private readonly ComboBox cboChucVu;
        private readonly ComboBox cboMaKhoa;
        private readonly ComboBox cboChiNhanh;

        public string Username => txtUsername.Text.Trim();
        public oracle_winform.Models.Employee.ChucVu ChucVu => (oracle_winform.Models.Employee.ChucVu)cboChucVu.SelectedIndex;
        public oracle_winform.Models.Employee.MaKhoa MaKhoa => (oracle_winform.Models.Employee.MaKhoa)cboMaKhoa.SelectedIndex;
        public oracle_winform.Models.Employee.ChiNhanh ChiNhanh => (oracle_winform.Models.Employee.ChiNhanh)cboChiNhanh.SelectedIndex;

        public UpdateLabelDialog(string username, string? currentChucVu = null, string? currentMaKhoa = null, string? currentChiNhanh = null)
        {
            Text = "Update Employee Label";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(460, 280);

            var lblUsername = new Label { Text = "CCCD / Username", AutoSize = true, Location = new Point(20, 20) };
            txtUsername = new TextBox { Location = new Point(20, 42), Width = 410, Text = username, ReadOnly = true };

            var lblChucVu = new Label { Text = "Chức vụ", AutoSize = true, Location = new Point(20, 75) };
            cboChucVu = new ComboBox { Location = new Point(20, 97), Width = 410, DropDownStyle = ComboBoxStyle.DropDownList };
            cboChucVu.Items.AddRange(new object[] { "GD", "LD", "NV" });

            var lblMaKhoa = new Label { Text = "Mã khoa", AutoSize = true, Location = new Point(20, 130) };
            cboMaKhoa = new ComboBox { Location = new Point(20, 152), Width = 410, DropDownStyle = ComboBoxStyle.DropDownList };
            cboMaKhoa.Items.AddRange(new object[] { "TH", "TK", "TM" });

            var lblChiNhanh = new Label { Text = "Chi nhánh", AutoSize = true, Location = new Point(20, 185) };
            cboChiNhanh = new ComboBox { Location = new Point(20, 207), Width = 410, DropDownStyle = ComboBoxStyle.DropDownList };
            cboChiNhanh.Items.AddRange(new object[] { "HCM", "HP", "HN" });

            cboChucVu.SelectedIndex = Math.Max(0, Array.IndexOf(new[] { "GD", "LD", "NV" }, currentChucVu ?? "NV"));
            cboMaKhoa.SelectedIndex = Math.Max(0, Array.IndexOf(new[] { "TH", "TK", "TM" }, currentMaKhoa ?? "TH"));
            cboChiNhanh.SelectedIndex = Math.Max(0, Array.IndexOf(new[] { "HCM", "HP", "HN" }, currentChiNhanh ?? "HCM"));

            var btnOk = new Button { Text = "Save", DialogResult = DialogResult.OK, Location = new Point(274, 240), Width = 75 };
            var btnCancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, Location = new Point(355, 240), Width = 75 };

            AcceptButton = btnOk;
            CancelButton = btnCancel;

            Controls.AddRange(new Control[] { lblUsername, txtUsername, lblChucVu, cboChucVu, lblMaKhoa, cboMaKhoa, lblChiNhanh, cboChiNhanh, btnOk, btnCancel });
        }
    }
}