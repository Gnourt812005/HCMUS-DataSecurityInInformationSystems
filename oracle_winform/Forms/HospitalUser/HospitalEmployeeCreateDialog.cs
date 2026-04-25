namespace oracle_winform.Forms.HospitalUser
{
    public class HospitalEmployeeCreateDialog : Form
    {
        private readonly TextBox txtUsername;
        private readonly TextBox txtPassword;
        private readonly ComboBox cboRole;

        public string Username => txtUsername.Text.Trim();
        public string Password => txtPassword.Text;
        public int Role => cboRole.SelectedIndex;

        public HospitalEmployeeCreateDialog()
        {
            Text = "Create Employee User";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(420, 230);

            var lblUsername = new Label { Text = "CCCD / Username", AutoSize = true, Location = new Point(20, 20) };
            txtUsername = new TextBox { Location = new Point(20, 42), Width = 370 };

            var lblPassword = new Label { Text = "Password", AutoSize = true, Location = new Point(20, 75) };
            txtPassword = new TextBox { Location = new Point(20, 97), Width = 370, UseSystemPasswordChar = true };

            var lblRole = new Label { Text = "Employee Type", AutoSize = true, Location = new Point(20, 130) };
            cboRole = new ComboBox { Location = new Point(20, 152), Width = 370, DropDownStyle = ComboBoxStyle.DropDownList };
            cboRole.Items.AddRange(new object[] { "Điều phối viên", "Bác sĩ", "Kỹ thuật viên" });
            cboRole.SelectedIndex = 0;

            var btnOk = new Button { Text = "Create", DialogResult = DialogResult.OK, Location = new Point(234, 188), Width = 75 };
            var btnCancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, Location = new Point(315, 188), Width = 75 };

            AcceptButton = btnOk;
            CancelButton = btnCancel;

            Controls.AddRange(new Control[] { lblUsername, txtUsername, lblPassword, txtPassword, lblRole, cboRole, btnOk, btnCancel });
        }
    }
}