namespace oracle_winform.Forms
{
    partial class UsersForm
    {
        private System.ComponentModel.IContainer components = null;
        private Panel pnlHeader;
        private Label lblTitle;
        private TextBox txtSearch;
        private Button btnSearch;
        private Button btnCreateUser;
        private DataGridView dgvUsers;
        private Panel pnlFooter;
        private Button btnPrevious;
        private Label lblPageInfo;
        private Button btnNext;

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
            this.pnlHeader = new Panel();
            this.lblTitle = new Label();
            this.txtSearch = new TextBox();
            this.btnSearch = new Button();
            this.btnCreateUser = new Button();
            this.dgvUsers = new DataGridView();
            this.pnlFooter = new Panel();
            this.btnPrevious = new Button();
            this.lblPageInfo = new Label();
            this.btnNext = new Button();

            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).BeginInit();
            this.pnlFooter.SuspendLayout();
            this.SuspendLayout();

            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = Color.FromArgb(248, 249, 250);
            this.pnlHeader.BorderStyle = BorderStyle.FixedSingle;
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.txtSearch);
            this.pnlHeader.Controls.Add(this.btnSearch);
            this.pnlHeader.Controls.Add(this.btnCreateUser);
            this.pnlHeader.Dock = DockStyle.Top;
            this.pnlHeader.Location = new Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new Size(1000, 80);

            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblTitle.Location = new Point(20, 25);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new Size(200, 30);
            this.lblTitle.Text = "User Management";

            // 
            // txtSearch
            // 
            this.txtSearch.Font = new Font("Segoe UI", 11F);
            this.txtSearch.Location = new Point(350, 27);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.PlaceholderText = "Search users...";
            this.txtSearch.Size = new Size(300, 27);
            this.txtSearch.KeyDown += TxtSearch_KeyDown;

            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = Color.FromArgb(13, 110, 253);
            this.btnSearch.FlatStyle = FlatStyle.Flat;
            this.btnSearch.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnSearch.ForeColor = Color.White;
            this.btnSearch.Location = new Point(660, 25);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new Size(90, 32);
            this.btnSearch.Text = "Search";
            this.btnSearch.Click += BtnSearch_Click;

            // 
            // btnCreateUser
            // 
            this.btnCreateUser.BackColor = Color.FromArgb(25, 135, 84);
            this.btnCreateUser.FlatStyle = FlatStyle.Flat;
            this.btnCreateUser.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnCreateUser.ForeColor = Color.White;
            this.btnCreateUser.Location = new Point(850, 25);
            this.btnCreateUser.Name = "btnCreateUser";
            this.btnCreateUser.Size = new Size(130, 32);
            this.btnCreateUser.Text = "+ Create User";
            this.btnCreateUser.Click += BtnCreateUser_Click;

            // 
            // dgvUsers
            // 
            this.dgvUsers.AllowUserToAddRows = false;
            this.dgvUsers.AllowUserToDeleteRows = false;
            this.dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvUsers.BackgroundColor = Color.White;
            this.dgvUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUsers.Dock = DockStyle.Fill;
            this.dgvUsers.Location = new Point(0, 80);
            this.dgvUsers.MultiSelect = false;
            this.dgvUsers.Name = "dgvUsers";
            this.dgvUsers.ReadOnly = true;
            this.dgvUsers.RowHeadersVisible = false;
            this.dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvUsers.Size = new Size(1000, 470);
            this.dgvUsers.CellDoubleClick += DgvUsers_CellDoubleClick;

            // 
            // pnlFooter
            // 
            this.pnlFooter.BackColor = Color.FromArgb(248, 249, 250);
            this.pnlFooter.BorderStyle = BorderStyle.FixedSingle;
            this.pnlFooter.Controls.Add(this.btnPrevious);
            this.pnlFooter.Controls.Add(this.lblPageInfo);
            this.pnlFooter.Controls.Add(this.btnNext);
            this.pnlFooter.Dock = DockStyle.Bottom;
            this.pnlFooter.Location = new Point(0, 550);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new Size(1000, 50);

            // 
            // btnPrevious
            // 
            this.btnPrevious.BackColor = Color.FromArgb(108, 117, 125);
            this.btnPrevious.FlatStyle = FlatStyle.Flat;
            this.btnPrevious.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnPrevious.ForeColor = Color.White;
            this.btnPrevious.Location = new Point(350, 10);
            this.btnPrevious.Name = "btnPrevious";
            this.btnPrevious.Size = new Size(100, 30);
            this.btnPrevious.Text = "? Previous";
            this.btnPrevious.Click += BtnPrevious_Click;

            // 
            // lblPageInfo
            // 
            this.lblPageInfo.AutoSize = true;
            this.lblPageInfo.Font = new Font("Segoe UI", 10F);
            this.lblPageInfo.Location = new Point(460, 15);
            this.lblPageInfo.Name = "lblPageInfo";
            this.lblPageInfo.Size = new Size(150, 19);
            this.lblPageInfo.Text = "Page 1 of 1";
            this.lblPageInfo.TextAlign = ContentAlignment.MiddleCenter;

            // 
            // btnNext
            // 
            this.btnNext.BackColor = Color.FromArgb(108, 117, 125);
            this.btnNext.FlatStyle = FlatStyle.Flat;
            this.btnNext.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnNext.ForeColor = Color.White;
            this.btnNext.Location = new Point(550, 10);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new Size(100, 30);
            this.btnNext.Text = "Next ?";
            this.btnNext.Click += BtnNext_Click;

            // 
            // UsersForm
            // 
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1000, 600);
            this.Controls.Add(this.dgvUsers);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.pnlHeader);
            this.Name = "UsersForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "User Management";
            this.Load += UsersForm_Load;

            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).EndInit();
            this.pnlFooter.ResumeLayout(false);
            this.pnlFooter.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
