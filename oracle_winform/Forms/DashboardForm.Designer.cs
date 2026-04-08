namespace oracle_winform.Forms
{
    partial class DashboardForm
    {
        private System.ComponentModel.IContainer components = null;
        private Panel pnlHeader;
        private Label lblTitle;
        private Label lblUser;
        private Label lblRole;
        private Button btnLogout;
        private Button btnNotification;
        private FlowLayoutPanel pnlDashboard;
        private Panel cardBenhNhan;
        private Label lblBenhNhanIcon;
        private Label lblBenhNhanTitle;
        private Label lblBenhNhanDesc;
        private Panel cardHsba;
        private Label lblHsbaIcon;
        private Label lblHsbaTitle;
        private Label lblHsbaDesc;
        private Panel cardDichVu;
        private Label lblDichVuIcon;
        private Label lblDichVuTitle;
        private Label lblDichVuDesc;
        private Panel cardThongTinNhanVien;
        private Label lblThongTinNvIcon;
        private Label lblThongTinNvTitle;
        private Label lblThongTinNvDesc;
        private Panel cardThongTinBenhNhan;
        private Label lblThongTinBnIcon;
        private Label lblThongTinBnTitle;
        private Label lblThongTinBnDesc;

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
            pnlHeader = new Panel();
            lblTitle = new Label();
            lblUser = new Label();
            lblRole = new Label();
            btnLogout = new Button();
            btnNotification = new Button();
            pnlDashboard = new FlowLayoutPanel();
            cardBenhNhan = new Panel();
            lblBenhNhanDesc = new Label();
            lblBenhNhanTitle = new Label();
            lblBenhNhanIcon = new Label();
            cardHsba = new Panel();
            lblHsbaDesc = new Label();
            lblHsbaTitle = new Label();
            lblHsbaIcon = new Label();
            cardDichVu = new Panel();
            lblDichVuDesc = new Label();
            lblDichVuTitle = new Label();
            lblDichVuIcon = new Label();
            cardThongTinNhanVien = new Panel();
            lblThongTinNvDesc = new Label();
            lblThongTinNvTitle = new Label();
            lblThongTinNvIcon = new Label();
            cardThongTinBenhNhan = new Panel();
            lblThongTinBnDesc = new Label();
            lblThongTinBnTitle = new Label();
            lblThongTinBnIcon = new Label();
            pnlHeader.SuspendLayout();
            pnlDashboard.SuspendLayout();
            cardBenhNhan.SuspendLayout();
            cardHsba.SuspendLayout();
            cardDichVu.SuspendLayout();
            cardThongTinNhanVien.SuspendLayout();
            cardThongTinBenhNhan.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(0, 102, 204);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(lblUser);
            pnlHeader.Controls.Add(lblRole);
            pnlHeader.Controls.Add(btnLogout);
            pnlHeader.Controls.Add(btnNotification);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(980, 90);
            pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(20, 25);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(388, 37);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Hospital Management Demo";
            // 
            // lblUser
            // 
            lblUser.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblUser.AutoSize = true;
            lblUser.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblUser.ForeColor = Color.White;
            lblUser.Location = new Point(630, 20);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(75, 19);
            lblUser.TabIndex = 1;
            lblUser.Text = "User: N/A";
            // 
            // lblRole
            // 
            lblRole.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblRole.AutoSize = true;
            lblRole.Font = new Font("Segoe UI", 10F);
            lblRole.ForeColor = Color.White;
            lblRole.Location = new Point(630, 44);
            lblRole.Name = "lblRole";
            lblRole.Size = new Size(66, 19);
            lblRole.TabIndex = 2;
            lblRole.Text = "Role: N/A";
            // 
            // btnLogout
            // 
            btnLogout.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLogout.BackColor = Color.FromArgb(220, 53, 69);
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(868, 27);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(92, 35);
            btnLogout.TabIndex = 3;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += BtnLogout_Click;
            // 
            // btnNotification
            // 
            btnNotification.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnNotification.BackColor = Color.Transparent;
            btnNotification.FlatAppearance.BorderSize = 0;
            btnNotification.FlatStyle = FlatStyle.Flat;
            btnNotification.Font = new Font("Segoe UI Emoji", 14F);
            btnNotification.ForeColor = Color.White;
            btnNotification.Location = new Point(827, 28);
            btnNotification.Name = "btnNotification";
            btnNotification.Size = new Size(35, 35);
            btnNotification.TabIndex = 4;
            btnNotification.Text = "🔔";
            btnNotification.UseVisualStyleBackColor = false;
            btnNotification.Click += BtnNotification_Click;
            // 
            // pnlDashboard
            // 
            pnlDashboard.AutoScroll = true;
            pnlDashboard.BackColor = Color.FromArgb(240, 242, 245);
            pnlDashboard.Controls.Add(cardBenhNhan);
            pnlDashboard.Controls.Add(cardHsba);
            pnlDashboard.Controls.Add(cardDichVu);
            pnlDashboard.Controls.Add(cardThongTinNhanVien);
            pnlDashboard.Controls.Add(cardThongTinBenhNhan);
            pnlDashboard.Dock = DockStyle.Fill;
            pnlDashboard.Location = new Point(0, 90);
            pnlDashboard.Name = "pnlDashboard";
            pnlDashboard.Padding = new Padding(40);
            pnlDashboard.Size = new Size(980, 550);
            pnlDashboard.TabIndex = 1;
            // 
            // cardBenhNhan
            // 
            cardBenhNhan.BackColor = Color.White;
            cardBenhNhan.BorderStyle = BorderStyle.FixedSingle;
            cardBenhNhan.Controls.Add(lblBenhNhanDesc);
            cardBenhNhan.Controls.Add(lblBenhNhanTitle);
            cardBenhNhan.Controls.Add(lblBenhNhanIcon);
            cardBenhNhan.Cursor = Cursors.Hand;
            cardBenhNhan.Location = new Point(43, 43);
            cardBenhNhan.Margin = new Padding(3, 3, 20, 20);
            cardBenhNhan.Name = "cardBenhNhan";
            cardBenhNhan.Size = new Size(210, 200);
            cardBenhNhan.TabIndex = 0;
            cardBenhNhan.Click += CardBenhNhan_Click;
            cardBenhNhan.MouseEnter += Card_MouseEnter;
            cardBenhNhan.MouseLeave += Card_MouseLeave;
            // 
            // lblBenhNhanDesc
            // 
            lblBenhNhanDesc.Cursor = Cursors.Hand;
            lblBenhNhanDesc.Font = new Font("Segoe UI", 9F);
            lblBenhNhanDesc.ForeColor = Color.FromArgb(108, 117, 125);
            lblBenhNhanDesc.Location = new Point(15, 128);
            lblBenhNhanDesc.Name = "lblBenhNhanDesc";
            lblBenhNhanDesc.Size = new Size(178, 52);
            lblBenhNhanDesc.TabIndex = 2;
            lblBenhNhanDesc.Text = "Danh sách và chi tiết bệnh nhân";
            lblBenhNhanDesc.TextAlign = ContentAlignment.TopCenter;
            lblBenhNhanDesc.Click += CardBenhNhan_Click;
            // 
            // lblBenhNhanTitle
            // 
            lblBenhNhanTitle.Cursor = Cursors.Hand;
            lblBenhNhanTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblBenhNhanTitle.Location = new Point(15, 84);
            lblBenhNhanTitle.Name = "lblBenhNhanTitle";
            lblBenhNhanTitle.Size = new Size(178, 30);
            lblBenhNhanTitle.TabIndex = 1;
            lblBenhNhanTitle.Text = "BỆNH NHÂN";
            lblBenhNhanTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblBenhNhanTitle.Click += CardBenhNhan_Click;
            // 
            // lblBenhNhanIcon
            // 
            lblBenhNhanIcon.Cursor = Cursors.Hand;
            lblBenhNhanIcon.Font = new Font("Segoe UI", 34F);
            lblBenhNhanIcon.Location = new Point(60, 20);
            lblBenhNhanIcon.Name = "lblBenhNhanIcon";
            lblBenhNhanIcon.Size = new Size(90, 58);
            lblBenhNhanIcon.TabIndex = 0;
            lblBenhNhanIcon.Text = "\U0001f9d1";
            lblBenhNhanIcon.TextAlign = ContentAlignment.MiddleCenter;
            lblBenhNhanIcon.Click += CardBenhNhan_Click;
            // 
            // cardHsba
            // 
            cardHsba.BackColor = Color.White;
            cardHsba.BorderStyle = BorderStyle.FixedSingle;
            cardHsba.Controls.Add(lblHsbaDesc);
            cardHsba.Controls.Add(lblHsbaTitle);
            cardHsba.Controls.Add(lblHsbaIcon);
            cardHsba.Cursor = Cursors.Hand;
            cardHsba.Location = new Point(276, 43);
            cardHsba.Margin = new Padding(3, 3, 20, 20);
            cardHsba.Name = "cardHsba";
            cardHsba.Size = new Size(210, 200);
            cardHsba.TabIndex = 1;
            cardHsba.Click += CardHsba_Click;
            cardHsba.MouseEnter += Card_MouseEnter;
            cardHsba.MouseLeave += Card_MouseLeave;
            // 
            // lblHsbaDesc
            // 
            lblHsbaDesc.Cursor = Cursors.Hand;
            lblHsbaDesc.Font = new Font("Segoe UI", 9F);
            lblHsbaDesc.ForeColor = Color.FromArgb(108, 117, 125);
            lblHsbaDesc.Location = new Point(15, 128);
            lblHsbaDesc.Name = "lblHsbaDesc";
            lblHsbaDesc.Size = new Size(178, 52);
            lblHsbaDesc.TabIndex = 2;
            lblHsbaDesc.Text = "Quản lý hồ sơ bệnh án";
            lblHsbaDesc.TextAlign = ContentAlignment.TopCenter;
            lblHsbaDesc.Click += CardHsba_Click;
            // 
            // lblHsbaTitle
            // 
            lblHsbaTitle.Cursor = Cursors.Hand;
            lblHsbaTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblHsbaTitle.Location = new Point(15, 84);
            lblHsbaTitle.Name = "lblHsbaTitle";
            lblHsbaTitle.Size = new Size(178, 30);
            lblHsbaTitle.TabIndex = 1;
            lblHsbaTitle.Text = "HỒ SƠ BỆNH ÁN";
            lblHsbaTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblHsbaTitle.Click += CardHsba_Click;
            // 
            // lblHsbaIcon
            // 
            lblHsbaIcon.Cursor = Cursors.Hand;
            lblHsbaIcon.Font = new Font("Segoe UI", 34F);
            lblHsbaIcon.Location = new Point(60, 20);
            lblHsbaIcon.Name = "lblHsbaIcon";
            lblHsbaIcon.Size = new Size(90, 58);
            lblHsbaIcon.TabIndex = 0;
            lblHsbaIcon.Text = "📋";
            lblHsbaIcon.TextAlign = ContentAlignment.MiddleCenter;
            lblHsbaIcon.Click += CardHsba_Click;
            // 
            // cardDichVu
            // 
            cardDichVu.BackColor = Color.White;
            cardDichVu.BorderStyle = BorderStyle.FixedSingle;
            cardDichVu.Controls.Add(lblDichVuDesc);
            cardDichVu.Controls.Add(lblDichVuTitle);
            cardDichVu.Controls.Add(lblDichVuIcon);
            cardDichVu.Cursor = Cursors.Hand;
            cardDichVu.Location = new Point(509, 43);
            cardDichVu.Margin = new Padding(3, 3, 20, 20);
            cardDichVu.Name = "cardDichVu";
            cardDichVu.Size = new Size(210, 200);
            cardDichVu.TabIndex = 2;
            cardDichVu.Click += CardDichVu_Click;
            cardDichVu.MouseEnter += Card_MouseEnter;
            cardDichVu.MouseLeave += Card_MouseLeave;
            // 
            // lblDichVuDesc
            // 
            lblDichVuDesc.Cursor = Cursors.Hand;
            lblDichVuDesc.Font = new Font("Segoe UI", 9F);
            lblDichVuDesc.ForeColor = Color.FromArgb(108, 117, 125);
            lblDichVuDesc.Location = new Point(15, 128);
            lblDichVuDesc.Name = "lblDichVuDesc";
            lblDichVuDesc.Size = new Size(178, 52);
            lblDichVuDesc.TabIndex = 2;
            lblDichVuDesc.Text = "Theo dõi dịch vụ cận lâm sàng";
            lblDichVuDesc.TextAlign = ContentAlignment.TopCenter;
            lblDichVuDesc.Click += CardDichVu_Click;
            // 
            // lblDichVuTitle
            // 
            lblDichVuTitle.Cursor = Cursors.Hand;
            lblDichVuTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblDichVuTitle.Location = new Point(15, 84);
            lblDichVuTitle.Name = "lblDichVuTitle";
            lblDichVuTitle.Size = new Size(178, 30);
            lblDichVuTitle.TabIndex = 1;
            lblDichVuTitle.Text = "DỊCH VỤ";
            lblDichVuTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblDichVuTitle.Click += CardDichVu_Click;
            // 
            // lblDichVuIcon
            // 
            lblDichVuIcon.Cursor = Cursors.Hand;
            lblDichVuIcon.Font = new Font("Segoe UI", 34F);
            lblDichVuIcon.Location = new Point(60, 20);
            lblDichVuIcon.Name = "lblDichVuIcon";
            lblDichVuIcon.Size = new Size(90, 58);
            lblDichVuIcon.TabIndex = 0;
            lblDichVuIcon.Text = "\U0001f9ea";
            lblDichVuIcon.TextAlign = ContentAlignment.MiddleCenter;
            lblDichVuIcon.Click += CardDichVu_Click;
            // 
            // cardThongTinNhanVien
            // 
            cardThongTinNhanVien.BackColor = Color.White;
            cardThongTinNhanVien.BorderStyle = BorderStyle.FixedSingle;
            cardThongTinNhanVien.Controls.Add(lblThongTinNvDesc);
            cardThongTinNhanVien.Controls.Add(lblThongTinNvTitle);
            cardThongTinNhanVien.Controls.Add(lblThongTinNvIcon);
            cardThongTinNhanVien.Cursor = Cursors.Hand;
            cardThongTinNhanVien.Location = new Point(43, 266);
            cardThongTinNhanVien.Margin = new Padding(3, 3, 20, 20);
            cardThongTinNhanVien.Name = "cardThongTinNhanVien";
            cardThongTinNhanVien.Size = new Size(210, 200);
            cardThongTinNhanVien.TabIndex = 3;
            cardThongTinNhanVien.Click += CardThongTinNhanVien_Click;
            cardThongTinNhanVien.MouseEnter += Card_MouseEnter;
            cardThongTinNhanVien.MouseLeave += Card_MouseLeave;
            // 
            // lblThongTinNvDesc
            // 
            lblThongTinNvDesc.Cursor = Cursors.Hand;
            lblThongTinNvDesc.Font = new Font("Segoe UI", 9F);
            lblThongTinNvDesc.ForeColor = Color.FromArgb(108, 117, 125);
            lblThongTinNvDesc.Location = new Point(15, 128);
            lblThongTinNvDesc.Name = "lblThongTinNvDesc";
            lblThongTinNvDesc.Size = new Size(178, 52);
            lblThongTinNvDesc.TabIndex = 2;
            lblThongTinNvDesc.Text = "Thông tin cá nhân nhân viên";
            lblThongTinNvDesc.TextAlign = ContentAlignment.TopCenter;
            lblThongTinNvDesc.Click += CardThongTinNhanVien_Click;
            // 
            // lblThongTinNvTitle
            // 
            lblThongTinNvTitle.Cursor = Cursors.Hand;
            lblThongTinNvTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblThongTinNvTitle.Location = new Point(15, 84);
            lblThongTinNvTitle.Name = "lblThongTinNvTitle";
            lblThongTinNvTitle.Size = new Size(178, 30);
            lblThongTinNvTitle.TabIndex = 1;
            lblThongTinNvTitle.Text = "THÔNG TIN NHÂN VIÊN";
            lblThongTinNvTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblThongTinNvTitle.Click += CardThongTinNhanVien_Click;
            // 
            // lblThongTinNvIcon
            // 
            lblThongTinNvIcon.Cursor = Cursors.Hand;
            lblThongTinNvIcon.Font = new Font("Segoe UI", 34F);
            lblThongTinNvIcon.Location = new Point(60, 20);
            lblThongTinNvIcon.Name = "lblThongTinNvIcon";
            lblThongTinNvIcon.Size = new Size(90, 58);
            lblThongTinNvIcon.TabIndex = 0;
            lblThongTinNvIcon.Text = "👨‍⚕️";
            lblThongTinNvIcon.TextAlign = ContentAlignment.MiddleCenter;
            lblThongTinNvIcon.Click += CardThongTinNhanVien_Click;
            // 
            // cardThongTinBenhNhan
            // 
            cardThongTinBenhNhan.BackColor = Color.White;
            cardThongTinBenhNhan.BorderStyle = BorderStyle.FixedSingle;
            cardThongTinBenhNhan.Controls.Add(lblThongTinBnDesc);
            cardThongTinBenhNhan.Controls.Add(lblThongTinBnTitle);
            cardThongTinBenhNhan.Controls.Add(lblThongTinBnIcon);
            cardThongTinBenhNhan.Cursor = Cursors.Hand;
            cardThongTinBenhNhan.Location = new Point(276, 266);
            cardThongTinBenhNhan.Margin = new Padding(3, 3, 20, 20);
            cardThongTinBenhNhan.Name = "cardThongTinBenhNhan";
            cardThongTinBenhNhan.Size = new Size(210, 200);
            cardThongTinBenhNhan.TabIndex = 4;
            cardThongTinBenhNhan.Click += CardThongTinBenhNhan_Click;
            cardThongTinBenhNhan.MouseEnter += Card_MouseEnter;
            cardThongTinBenhNhan.MouseLeave += Card_MouseLeave;
            // 
            // lblThongTinBnDesc
            // 
            lblThongTinBnDesc.Cursor = Cursors.Hand;
            lblThongTinBnDesc.Font = new Font("Segoe UI", 9F);
            lblThongTinBnDesc.ForeColor = Color.FromArgb(108, 117, 125);
            lblThongTinBnDesc.Location = new Point(15, 128);
            lblThongTinBnDesc.Name = "lblThongTinBnDesc";
            lblThongTinBnDesc.Size = new Size(178, 52);
            lblThongTinBnDesc.TabIndex = 2;
            lblThongTinBnDesc.Text = "Thông tin cá nhân bệnh nhân";
            lblThongTinBnDesc.TextAlign = ContentAlignment.TopCenter;
            lblThongTinBnDesc.Click += CardThongTinBenhNhan_Click;
            // 
            // lblThongTinBnTitle
            // 
            lblThongTinBnTitle.Cursor = Cursors.Hand;
            lblThongTinBnTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblThongTinBnTitle.Location = new Point(15, 84);
            lblThongTinBnTitle.Name = "lblThongTinBnTitle";
            lblThongTinBnTitle.Size = new Size(178, 30);
            lblThongTinBnTitle.TabIndex = 1;
            lblThongTinBnTitle.Text = "THÔNG TIN CÁ NHÂN";
            lblThongTinBnTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblThongTinBnTitle.Click += CardThongTinBenhNhan_Click;
            // 
            // lblThongTinBnIcon
            // 
            lblThongTinBnIcon.Cursor = Cursors.Hand;
            lblThongTinBnIcon.Font = new Font("Segoe UI", 34F);
            lblThongTinBnIcon.Location = new Point(60, 20);
            lblThongTinBnIcon.Name = "lblThongTinBnIcon";
            lblThongTinBnIcon.Size = new Size(90, 58);
            lblThongTinBnIcon.TabIndex = 0;
            lblThongTinBnIcon.Text = "\U0001f9fe";
            lblThongTinBnIcon.TextAlign = ContentAlignment.MiddleCenter;
            lblThongTinBnIcon.Click += CardThongTinBenhNhan_Click;
            // 
            // DashboardForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(240, 242, 245);
            ClientSize = new Size(980, 640);
            Controls.Add(pnlDashboard);
            Controls.Add(pnlHeader);
            MinimumSize = new Size(760, 520);
            Name = "DashboardForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hospital Dashboard";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlDashboard.ResumeLayout(false);
            cardBenhNhan.ResumeLayout(false);
            cardHsba.ResumeLayout(false);
            cardDichVu.ResumeLayout(false);
            cardThongTinNhanVien.ResumeLayout(false);
            cardThongTinBenhNhan.ResumeLayout(false);
            ResumeLayout(false);
        }

        private void ConfigureCard(Panel card, Label icon, Label title, Label desc, string iconText, string titleText, string descText, EventHandler click)
        {
            card.BackColor = Color.White;
            card.BorderStyle = BorderStyle.FixedSingle;
            card.Cursor = Cursors.Hand;
            card.Margin = new Padding(3, 3, 20, 20);
            card.Size = new Size(210, 200);
            card.Click += click;
            card.MouseEnter += Card_MouseEnter;
            card.MouseLeave += Card_MouseLeave;

            icon.Cursor = Cursors.Hand;
            icon.Font = new Font("Segoe UI", 34F);
            icon.Location = new Point(60, 20);
            icon.Size = new Size(90, 58);
            icon.Text = iconText;
            icon.TextAlign = ContentAlignment.MiddleCenter;
            icon.Click += click;

            title.Cursor = Cursors.Hand;
            title.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            title.Location = new Point(15, 84);
            title.Size = new Size(178, 30);
            title.Text = titleText;
            title.TextAlign = ContentAlignment.MiddleCenter;
            title.Click += click;

            desc.Cursor = Cursors.Hand;
            desc.Font = new Font("Segoe UI", 9F);
            desc.ForeColor = Color.FromArgb(108, 117, 125);
            desc.Location = new Point(15, 128);
            desc.Size = new Size(178, 52);
            desc.Text = descText;
            desc.TextAlign = ContentAlignment.TopCenter;
            desc.Click += click;

            card.Controls.Add(desc);
            card.Controls.Add(title);
            card.Controls.Add(icon);
        }
    }
}
