namespace oracle_winform.Forms.HospitalUser
{
    public class UpdateLabelDialog : Form
    {
        private readonly TextBox txtUsername;
        private readonly ComboBox cboChucVu;
        private readonly ComboBox cboMaKhoa;
        private readonly ComboBox cboChiNhanh;

        public string Username => txtUsername.Text.Trim();
        public string ChucVu => ((ComboBoxItem?)cboChucVu.SelectedItem)?.Code ?? "NV";
        public string MaKhoa => ((ComboBoxItem?)cboMaKhoa.SelectedItem)?.Code ?? "TH";
        public string ChiNhanh => ((ComboBoxItem?)cboChiNhanh.SelectedItem)?.Code ?? "HCM";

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
            foreach (var (code, display) in HospitalUserMappings.GetChucVuOptions())
            {
                cboChucVu.Items.Add(new ComboBoxItem { Code = code, Display = display });
            }

            var lblMaKhoa = new Label { Text = "Mã khoa", AutoSize = true, Location = new Point(20, 130) };
            cboMaKhoa = new ComboBox { Location = new Point(20, 152), Width = 410, DropDownStyle = ComboBoxStyle.DropDownList };
            foreach (var (code, display) in HospitalUserMappings.GetMaKhoaOptions())
            {
                cboMaKhoa.Items.Add(new ComboBoxItem { Code = code, Display = display });
            }

            var lblChiNhanh = new Label { Text = "Chi nhánh", AutoSize = true, Location = new Point(20, 185) };
            cboChiNhanh = new ComboBox { Location = new Point(20, 207), Width = 410, DropDownStyle = ComboBoxStyle.DropDownList };
            foreach (var (code, display) in HospitalUserMappings.GetChiNhanhOptions())
            {
                cboChiNhanh.Items.Add(new ComboBoxItem { Code = code, Display = display });
            }

            // Set selected values
            SetSelectedValue(cboChucVu, currentChucVu ?? "NV");
            SetSelectedValue(cboMaKhoa, currentMaKhoa ?? "TH");
            SetSelectedValue(cboChiNhanh, currentChiNhanh ?? "HCM");

            var btnOk = new Button { Text = "Save", DialogResult = DialogResult.OK, Location = new Point(274, 240), Width = 75 };
            var btnCancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, Location = new Point(355, 240), Width = 75 };

            AcceptButton = btnOk;
            CancelButton = btnCancel;

            Controls.AddRange(new Control[] { lblUsername, txtUsername, lblChucVu, cboChucVu, lblMaKhoa, cboMaKhoa, lblChiNhanh, cboChiNhanh, btnOk, btnCancel });
        }

        private void SetSelectedValue(ComboBox combo, string code)
        {
            for (int i = 0; i < combo.Items.Count; i++)
            {
                if (combo.Items[i] is ComboBoxItem item && item.Code == code)
                {
                    combo.SelectedIndex = i;
                    return;
                }
            }
            if (combo.Items.Count > 0)
            {
                combo.SelectedIndex = 0;
            }
        }

        private class ComboBoxItem
        {
            public string Code { get; set; } = string.Empty;
            public string Display { get; set; } = string.Empty;

            public override string ToString() => Display;
        }
    }
}