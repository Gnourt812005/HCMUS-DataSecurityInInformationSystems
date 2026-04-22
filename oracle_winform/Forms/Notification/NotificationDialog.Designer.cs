namespace oracle_winform.Forms.Dialogs
{
    partial class NotificationDialog
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvNotifications;
        private System.Windows.Forms.Button btnClose;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            dgvNotifications = new DataGridView();
            btnClose = new Button();
            btnCreateNotification = new Button();
            btnPreviousPage = new Button();
            lblPageInfo = new Label();
            btnNextPage = new Button();
            txtSearch = new TextBox();
            btnSearch = new Button();
            dtpSearchDate = new DateTimePicker();
            chkSearchByDate = new CheckBox();
            colMaTB = new DataGridViewTextBoxColumn();
            colNoiDung = new DataGridViewTextBoxColumn();
            colNgayGio = new DataGridViewTextBoxColumn();
            colDiaDiem = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvNotifications).BeginInit();
            SuspendLayout();
            // 
            // dgvNotifications
            // 
            dgvNotifications.AllowUserToAddRows = false;
            dgvNotifications.AllowUserToDeleteRows = false;
            dgvNotifications.AutoGenerateColumns = false;
            dgvNotifications.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvNotifications.Columns.AddRange(new DataGridViewColumn[] { colMaTB, colNoiDung, colNgayGio, colDiaDiem });
            dgvNotifications.Location = new Point(12, 45);
            dgvNotifications.Name = "dgvNotifications";
            dgvNotifications.ReadOnly = true;
            dgvNotifications.RowHeadersVisible = false;
            dgvNotifications.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvNotifications.Size = new Size(660, 252);
            dgvNotifications.TabIndex = 0;
            // 
            // colMaTB
            // 
            colMaTB.DataPropertyName = "MaTB";
            colMaTB.HeaderText = "Mã TB";
            colMaTB.Name = "colMaTB";
            colMaTB.ReadOnly = true;
            colMaTB.Width = 80;
            // 
            // colNoiDung
            // 
            colNoiDung.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colNoiDung.DataPropertyName = "NoiDung";
            colNoiDung.HeaderText = "Nội dung";
            colNoiDung.Name = "colNoiDung";
            colNoiDung.ReadOnly = true;
            // 
            // colNgayGio
            // 
            colNgayGio.DataPropertyName = "NgayGio";
            colNgayGio.DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy HH:mm" };
            colNgayGio.HeaderText = "Ngày giờ";
            colNgayGio.Name = "colNgayGio";
            colNgayGio.ReadOnly = true;
            colNgayGio.Width = 130;
            // 
            // colDiaDiem
            // 
            colDiaDiem.DataPropertyName = "DiaDiem";
            colDiaDiem.HeaderText = "Địa điểm";
            colDiaDiem.Name = "colDiaDiem";
            colDiaDiem.ReadOnly = true;
            colDiaDiem.Width = 150;
            // 
            // btnClose
            // 
            btnClose.Location = new Point(597, 305);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(75, 25);
            btnClose.TabIndex = 1;
            btnClose.Text = "Đóng";
            btnClose.UseVisualStyleBackColor = true;
            // 
            // btnCreateNotification
            // 
            btnCreateNotification.Location = new Point(557, 11);
            btnCreateNotification.Name = "btnCreateNotification";
            btnCreateNotification.Size = new Size(115, 25);
            btnCreateNotification.TabIndex = 2;
            btnCreateNotification.Text = "Tạo thông báo";
            btnCreateNotification.UseVisualStyleBackColor = true;
            // 
            // btnPreviousPage
            // 
            btnPreviousPage.Location = new Point(178, 303);
            btnPreviousPage.Name = "btnPreviousPage";
            btnPreviousPage.Size = new Size(90, 26);
            btnPreviousPage.TabIndex = 3;
            btnPreviousPage.Text = "<";
            btnPreviousPage.UseVisualStyleBackColor = true;
            // 
            // lblPageInfo
            // 
            lblPageInfo.Location = new Point(274, 307);
            lblPageInfo.Name = "lblPageInfo";
            lblPageInfo.Size = new Size(120, 18);
            lblPageInfo.TabIndex = 4;
            lblPageInfo.Text = "Trang 1 / 1";
            lblPageInfo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnNextPage
            // 
            btnNextPage.Location = new Point(400, 303);
            btnNextPage.Name = "btnNextPage";
            btnNextPage.Size = new Size(90, 26);
            btnNextPage.TabIndex = 5;
            btnNextPage.Text = ">";
            btnNextPage.UseVisualStyleBackColor = true;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(12, 12);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Tìm kiếm thông tin";
            txtSearch.Size = new Size(181, 23);
            txtSearch.TabIndex = 6;
            // 
            // btnSearch
            // 
            btnSearch.Font = new Font("Segoe UI Emoji", 9F);
            btnSearch.Location = new Point(200, 11);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(35, 25);
            btnSearch.TabIndex = 7;
            btnSearch.Text = "🔍";
            btnSearch.UseVisualStyleBackColor = true;
            // 
            // dtpSearchDate
            // 
            dtpSearchDate.Enabled = false;
            dtpSearchDate.Format = DateTimePickerFormat.Short;
            dtpSearchDate.Location = new Point(342, 12);
            dtpSearchDate.Name = "dtpSearchDate";
            dtpSearchDate.Size = new Size(120, 23);
            dtpSearchDate.TabIndex = 8;
            // 
            // chkSearchByDate
            // 
            chkSearchByDate.AutoSize = true;
            chkSearchByDate.Location = new Point(252, 14);
            chkSearchByDate.Name = "chkSearchByDate";
            chkSearchByDate.Size = new Size(84, 19);
            chkSearchByDate.TabIndex = 9;
            chkSearchByDate.Text = "Theo ngày:";
            chkSearchByDate.UseVisualStyleBackColor = true;
            // 
            // NotificationDialog
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(684, 341);
            Controls.Add(btnCreateNotification);
            Controls.Add(btnSearch);
            Controls.Add(dtpSearchDate);
            Controls.Add(chkSearchByDate);
            Controls.Add(txtSearch);
            Controls.Add(btnPreviousPage);
            Controls.Add(lblPageInfo);
            Controls.Add(btnNextPage);
            Controls.Add(btnClose);
            Controls.Add(dgvNotifications);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "NotificationDialog";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Thông báo";
            ((System.ComponentModel.ISupportInitialize)dgvNotifications).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Button btnPreviousPage;
        private Label lblPageInfo;
        private Button btnNextPage;
        private Button btnCreateNotification;
        private TextBox txtSearch;
        private Button btnSearch;
        private DateTimePicker dtpSearchDate;
        private CheckBox chkSearchByDate;
        private DataGridViewTextBoxColumn colMaTB;
        private DataGridViewTextBoxColumn colNoiDung;
        private DataGridViewTextBoxColumn colNgayGio;
        private DataGridViewTextBoxColumn colDiaDiem;
    }
}