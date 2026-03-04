namespace oracle_winform.Components
{
    partial class PrivilegeManagementPanel
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            pnlLeft = new Panel();
            btnNext = new Button();
            lblPageInfo = new Label();
            btnPrevious = new Button();
            lstObjects = new ListBox();
            btnSearch = new Button();
            txtSearch = new TextBox();
            chkShowSystemObjects = new CheckBox();
            cboObjectType = new ComboBox();
            lblObjects = new Label();
            pnlRight = new Panel();
            pnlCurrentPrivileges = new Panel();
            lblCurrentPrivilegesTitle = new Label();
            lblCurrentPrivilegesValue = new Label();
            btnRevoke = new Button();
            btnGrant = new Button();
            chkWithGrantOption = new CheckBox();
            chkColumns = new CheckedListBox();
            lblColumns = new Label();
            chkPrivileges = new CheckedListBox();
            lblPrivileges = new Label();
            pnlLeft.SuspendLayout();
            pnlRight.SuspendLayout();
            pnlCurrentPrivileges.SuspendLayout();
            SuspendLayout();
            // 
            // pnlLeft
            // 
            pnlLeft.BorderStyle = BorderStyle.FixedSingle;
            pnlLeft.Controls.Add(btnNext);
            pnlLeft.Controls.Add(lblPageInfo);
            pnlLeft.Controls.Add(btnPrevious);
            pnlLeft.Controls.Add(lstObjects);
            pnlLeft.Controls.Add(btnSearch);
            pnlLeft.Controls.Add(txtSearch);
            pnlLeft.Controls.Add(chkShowSystemObjects);
            pnlLeft.Controls.Add(cboObjectType);
            pnlLeft.Controls.Add(lblObjects);
            pnlLeft.Location = new Point(0, 0);
            pnlLeft.Name = "pnlLeft";
            pnlLeft.Padding = new Padding(10);
            pnlLeft.Size = new Size(300, 550);
            pnlLeft.TabIndex = 0;
            // 
            // btnNext
            // 
            btnNext.Location = new Point(230, 485);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(60, 25);
            btnNext.TabIndex = 8;
            btnNext.Text = "▶";
            btnNext.UseVisualStyleBackColor = true;
            btnNext.Click += BtnNext_Click;
            // 
            // lblPageInfo
            // 
            lblPageInfo.Location = new Point(80, 485);
            lblPageInfo.Name = "lblPageInfo";
            lblPageInfo.Size = new Size(140, 25);
            lblPageInfo.TabIndex = 7;
            lblPageInfo.Text = "Page 1 / 1";
            lblPageInfo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnPrevious
            // 
            btnPrevious.Location = new Point(10, 485);
            btnPrevious.Name = "btnPrevious";
            btnPrevious.Size = new Size(60, 25);
            btnPrevious.TabIndex = 6;
            btnPrevious.Text = "◀";
            btnPrevious.UseVisualStyleBackColor = true;
            btnPrevious.Click += BtnPrevious_Click;
            // 
            // lstObjects
            // 
            lstObjects.FormattingEnabled = true;
            lstObjects.Location = new Point(10, 95);
            lstObjects.Name = "lstObjects";
            lstObjects.Size = new Size(280, 379);
            lstObjects.TabIndex = 5;
            lstObjects.SelectedIndexChanged += LstObjects_SelectedIndexChanged;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(220, 65);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(70, 23);
            btnSearch.TabIndex = 4;
            btnSearch.Text = "🔍";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += BtnSearch_Click;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(10, 65);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search...";
            txtSearch.Size = new Size(200, 23);
            txtSearch.TabIndex = 3;
            txtSearch.KeyDown += TxtSearch_KeyDown;
            // 
            // chkShowSystemObjects
            // 
            chkShowSystemObjects.AutoSize = true;
            chkShowSystemObjects.Location = new Point(220, 37);
            chkShowSystemObjects.Name = "chkShowSystemObjects";
            chkShowSystemObjects.Size = new Size(64, 19);
            chkShowSystemObjects.TabIndex = 2;
            chkShowSystemObjects.Text = "System";
            chkShowSystemObjects.UseVisualStyleBackColor = true;
            chkShowSystemObjects.CheckedChanged += ChkShowSystemObjects_CheckedChanged;
            // 
            // cboObjectType
            // 
            cboObjectType.DropDownStyle = ComboBoxStyle.DropDownList;
            cboObjectType.FormattingEnabled = true;
            cboObjectType.Location = new Point(10, 35);
            cboObjectType.Name = "cboObjectType";
            cboObjectType.Size = new Size(200, 23);
            cboObjectType.TabIndex = 1;
            cboObjectType.SelectedIndexChanged += CboObjectType_SelectedIndexChanged;
            // 
            // lblObjects
            // 
            lblObjects.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblObjects.Location = new Point(10, 10);
            lblObjects.Name = "lblObjects";
            lblObjects.Size = new Size(280, 20);
            lblObjects.TabIndex = 0;
            lblObjects.Text = "Database Objects";
            // 
            // pnlRight
            // 
            pnlRight.BorderStyle = BorderStyle.FixedSingle;
            pnlRight.Controls.Add(pnlCurrentPrivileges);
            pnlRight.Controls.Add(btnRevoke);
            pnlRight.Controls.Add(btnGrant);
            pnlRight.Controls.Add(chkWithGrantOption);
            pnlRight.Controls.Add(chkColumns);
            pnlRight.Controls.Add(lblColumns);
            pnlRight.Controls.Add(chkPrivileges);
            pnlRight.Controls.Add(lblPrivileges);
            pnlRight.Location = new Point(310, 0);
            pnlRight.Name = "pnlRight";
            pnlRight.Padding = new Padding(10);
            pnlRight.Size = new Size(540, 550);
            pnlRight.TabIndex = 1;
            // 
            // pnlCurrentPrivileges
            // 
            pnlCurrentPrivileges.BackColor = Color.FromArgb(255, 250, 205);
            pnlCurrentPrivileges.BorderStyle = BorderStyle.FixedSingle;
            pnlCurrentPrivileges.Controls.Add(lblCurrentPrivilegesTitle);
            pnlCurrentPrivileges.Controls.Add(lblCurrentPrivilegesValue);
            pnlCurrentPrivileges.Location = new Point(10, 289);
            pnlCurrentPrivileges.Name = "pnlCurrentPrivileges";
            pnlCurrentPrivileges.Padding = new Padding(10);
            pnlCurrentPrivileges.Size = new Size(520, 180);
            pnlCurrentPrivileges.TabIndex = 4;
            // 
            // lblCurrentPrivilegesTitle
            // 
            lblCurrentPrivilegesTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCurrentPrivilegesTitle.ForeColor = Color.FromArgb(133, 100, 4);
            lblCurrentPrivilegesTitle.Location = new Point(5, 5);
            lblCurrentPrivilegesTitle.Name = "lblCurrentPrivilegesTitle";
            lblCurrentPrivilegesTitle.Size = new Size(500, 25);
            lblCurrentPrivilegesTitle.TabIndex = 0;
            lblCurrentPrivilegesTitle.Text = "📋 Current Granted Privileges for Selected Object:";
            // 
            // lblCurrentPrivilegesValue
            // 
            lblCurrentPrivilegesValue.Font = new Font("Segoe UI", 9F);
            lblCurrentPrivilegesValue.ForeColor = Color.FromArgb(133, 100, 4);
            lblCurrentPrivilegesValue.Location = new Point(5, 30);
            lblCurrentPrivilegesValue.Name = "lblCurrentPrivilegesValue";
            lblCurrentPrivilegesValue.Size = new Size(500, 140);
            lblCurrentPrivilegesValue.TabIndex = 1;
            lblCurrentPrivilegesValue.Text = "No object selected";
            // 
            // btnRevoke
            // 
            btnRevoke.BackColor = Color.FromArgb(220, 53, 69);
            btnRevoke.FlatAppearance.BorderSize = 0;
            btnRevoke.FlatStyle = FlatStyle.Flat;
            btnRevoke.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRevoke.ForeColor = Color.White;
            btnRevoke.Location = new Point(280, 475);
            btnRevoke.Name = "btnRevoke";
            btnRevoke.Size = new Size(250, 35);
            btnRevoke.TabIndex = 7;
            btnRevoke.Text = "Revoke Privileges";
            btnRevoke.UseVisualStyleBackColor = false;
            btnRevoke.Click += BtnRevoke_Click;
            // 
            // btnGrant
            // 
            btnGrant.BackColor = Color.FromArgb(13, 110, 253);
            btnGrant.FlatAppearance.BorderSize = 0;
            btnGrant.FlatStyle = FlatStyle.Flat;
            btnGrant.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnGrant.ForeColor = Color.White;
            btnGrant.Location = new Point(10, 475);
            btnGrant.Name = "btnGrant";
            btnGrant.Size = new Size(250, 35);
            btnGrant.TabIndex = 6;
            btnGrant.Text = "Grant Privileges";
            btnGrant.UseVisualStyleBackColor = false;
            btnGrant.Click += BtnGrant_Click;
            // 
            // chkWithGrantOption
            // 
            chkWithGrantOption.AutoSize = true;
            chkWithGrantOption.Location = new Point(10, 225);
            chkWithGrantOption.Name = "chkWithGrantOption";
            chkWithGrantOption.Size = new Size(123, 19);
            chkWithGrantOption.TabIndex = 5;
            chkWithGrantOption.Text = "With Grant Option";
            chkWithGrantOption.UseVisualStyleBackColor = true;
            // 
            // chkColumns
            // 
            chkColumns.CheckOnClick = true;
            chkColumns.Enabled = false;
            chkColumns.FormattingEnabled = true;
            chkColumns.Location = new Point(270, 35);
            chkColumns.Name = "chkColumns";
            chkColumns.Size = new Size(260, 184);
            chkColumns.TabIndex = 3;
            // 
            // lblColumns
            // 
            lblColumns.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblColumns.Location = new Point(270, 10);
            lblColumns.Name = "lblColumns";
            lblColumns.Size = new Size(260, 20);
            lblColumns.TabIndex = 2;
            lblColumns.Text = "Column-Level (SELECT/INSERT/UPDATE)";
            // 
            // chkPrivileges
            // 
            chkPrivileges.CheckOnClick = true;
            chkPrivileges.FormattingEnabled = true;
            chkPrivileges.Location = new Point(10, 35);
            chkPrivileges.Name = "chkPrivileges";
            chkPrivileges.Size = new Size(250, 184);
            chkPrivileges.TabIndex = 1;
            chkPrivileges.ItemCheck += ChkPrivileges_ItemCheck;
            // 
            // lblPrivileges
            // 
            lblPrivileges.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblPrivileges.Location = new Point(10, 10);
            lblPrivileges.Name = "lblPrivileges";
            lblPrivileges.Size = new Size(250, 20);
            lblPrivileges.TabIndex = 0;
            lblPrivileges.Text = "Object-Level Privileges";
            // 
            // PrivilegeManagementPanel
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(pnlRight);
            Controls.Add(pnlLeft);
            Name = "PrivilegeManagementPanel";
            Size = new Size(860, 550);
            pnlLeft.ResumeLayout(false);
            pnlLeft.PerformLayout();
            pnlRight.ResumeLayout(false);
            pnlRight.PerformLayout();
            pnlCurrentPrivileges.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlLeft;
        private Label lblObjects;
        private ComboBox cboObjectType;
        private CheckBox chkShowSystemObjects;
        private TextBox txtSearch;
        private Button btnSearch;
        private ListBox lstObjects;
        private Button btnPrevious;
        private Label lblPageInfo;
        private Button btnNext;
        private Panel pnlRight;
        private Label lblPrivileges;
        private CheckedListBox chkPrivileges;
        private Label lblColumns;
        private CheckedListBox chkColumns;
        // ✅ NEW
        private Panel pnlCurrentPrivileges;
        private Label lblCurrentPrivilegesTitle;
        private Label lblCurrentPrivilegesValue;
        private CheckBox chkWithGrantOption;
        private Button btnGrant;
        private Button btnRevoke;
    }
}