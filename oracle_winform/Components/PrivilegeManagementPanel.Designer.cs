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
            chkGrantOptionPrivileges = new CheckedListBox();
            chkWithGrantOption = new CheckBox();
            flpPrivileges = new FlowLayoutPanel();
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
            pnlLeft.Margin = new Padding(4, 5, 4, 5);
            pnlLeft.Name = "pnlLeft";
            pnlLeft.Padding = new Padding(14, 17, 14, 17);
            pnlLeft.Size = new Size(428, 915);
            pnlLeft.TabIndex = 0;
            // 
            // btnNext
            // 
            btnNext.Location = new Point(329, 808);
            btnNext.Margin = new Padding(4, 5, 4, 5);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(86, 42);
            btnNext.TabIndex = 8;
            btnNext.Text = "▶";
            btnNext.UseVisualStyleBackColor = true;
            btnNext.Click += BtnNext_Click;
            // 
            // lblPageInfo
            // 
            lblPageInfo.Location = new Point(114, 808);
            lblPageInfo.Margin = new Padding(4, 0, 4, 0);
            lblPageInfo.Name = "lblPageInfo";
            lblPageInfo.Size = new Size(200, 42);
            lblPageInfo.TabIndex = 7;
            lblPageInfo.Text = "Page 1 / 1";
            lblPageInfo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnPrevious
            // 
            btnPrevious.Location = new Point(14, 808);
            btnPrevious.Margin = new Padding(4, 5, 4, 5);
            btnPrevious.Name = "btnPrevious";
            btnPrevious.Size = new Size(86, 42);
            btnPrevious.TabIndex = 6;
            btnPrevious.Text = "◀";
            btnPrevious.UseVisualStyleBackColor = true;
            btnPrevious.Click += BtnPrevious_Click;
            // 
            // lstObjects
            // 
            lstObjects.FormattingEnabled = true;
            lstObjects.Location = new Point(14, 158);
            lstObjects.Margin = new Padding(4, 5, 4, 5);
            lstObjects.Name = "lstObjects";
            lstObjects.Size = new Size(398, 629);
            lstObjects.TabIndex = 5;
            lstObjects.SelectedIndexChanged += LstObjects_SelectedIndexChanged;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(314, 108);
            btnSearch.Margin = new Padding(4, 5, 4, 5);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(100, 38);
            btnSearch.TabIndex = 4;
            btnSearch.Text = "🔍";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += BtnSearch_Click;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(14, 108);
            txtSearch.Margin = new Padding(4, 5, 4, 5);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search...";
            txtSearch.Size = new Size(284, 31);
            txtSearch.TabIndex = 3;
            txtSearch.KeyDown += TxtSearch_KeyDown;
            // 
            // chkShowSystemObjects
            // 
            chkShowSystemObjects.AutoSize = true;
            chkShowSystemObjects.Location = new Point(314, 62);
            chkShowSystemObjects.Margin = new Padding(4, 5, 4, 5);
            chkShowSystemObjects.Name = "chkShowSystemObjects";
            chkShowSystemObjects.Size = new Size(95, 29);
            chkShowSystemObjects.TabIndex = 2;
            chkShowSystemObjects.Text = "System";
            chkShowSystemObjects.UseVisualStyleBackColor = true;
            chkShowSystemObjects.CheckedChanged += ChkShowSystemObjects_CheckedChanged;
            // 
            // cboObjectType
            // 
            cboObjectType.DropDownStyle = ComboBoxStyle.DropDownList;
            cboObjectType.FormattingEnabled = true;
            cboObjectType.Location = new Point(14, 58);
            cboObjectType.Margin = new Padding(4, 5, 4, 5);
            cboObjectType.Name = "cboObjectType";
            cboObjectType.Size = new Size(284, 33);
            cboObjectType.TabIndex = 1;
            cboObjectType.SelectedIndexChanged += CboObjectType_SelectedIndexChanged;
            // 
            // lblObjects
            // 
            lblObjects.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblObjects.Location = new Point(14, 17);
            lblObjects.Margin = new Padding(4, 0, 4, 0);
            lblObjects.Name = "lblObjects";
            lblObjects.Size = new Size(400, 33);
            lblObjects.TabIndex = 0;
            lblObjects.Text = "Database Objects";
            // 
            // pnlRight
            // 
            pnlRight.BorderStyle = BorderStyle.FixedSingle;
            pnlRight.Controls.Add(pnlCurrentPrivileges);
            pnlRight.Controls.Add(btnRevoke);
            pnlRight.Controls.Add(btnGrant);
            pnlRight.Controls.Add(chkGrantOptionPrivileges);
            pnlRight.Controls.Add(chkWithGrantOption);
            pnlRight.Controls.Add(flpPrivileges);
            pnlRight.Controls.Add(lblPrivileges);
            pnlRight.Location = new Point(443, 0);
            pnlRight.Margin = new Padding(4, 5, 4, 5);
            pnlRight.Name = "pnlRight";
            pnlRight.Padding = new Padding(14, 17, 14, 17);
            pnlRight.Size = new Size(771, 915);
            pnlRight.TabIndex = 1;
            // 
            // pnlCurrentPrivileges
            // 
            pnlCurrentPrivileges.BackColor = Color.FromArgb(255, 250, 205);
            pnlCurrentPrivileges.BorderStyle = BorderStyle.FixedSingle;
            pnlCurrentPrivileges.Controls.Add(lblCurrentPrivilegesTitle);
            pnlCurrentPrivileges.Controls.Add(lblCurrentPrivilegesValue);
            pnlCurrentPrivileges.Location = new Point(14, 572);
            pnlCurrentPrivileges.Margin = new Padding(4, 5, 4, 5);
            pnlCurrentPrivileges.Name = "pnlCurrentPrivileges";
            pnlCurrentPrivileges.Padding = new Padding(14, 17, 14, 17);
            pnlCurrentPrivileges.Size = new Size(742, 209);
            pnlCurrentPrivileges.TabIndex = 4;
            // 
            // lblCurrentPrivilegesTitle
            // 
            lblCurrentPrivilegesTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCurrentPrivilegesTitle.ForeColor = Color.FromArgb(133, 100, 4);
            lblCurrentPrivilegesTitle.Location = new Point(7, 8);
            lblCurrentPrivilegesTitle.Margin = new Padding(4, 0, 4, 0);
            lblCurrentPrivilegesTitle.Name = "lblCurrentPrivilegesTitle";
            lblCurrentPrivilegesTitle.Size = new Size(714, 30);
            lblCurrentPrivilegesTitle.TabIndex = 0;
            lblCurrentPrivilegesTitle.Text = "📋 Current Granted Privileges for Selected Object:";
            // 
            // lblCurrentPrivilegesValue
            // 
            lblCurrentPrivilegesValue.Font = new Font("Segoe UI", 9F);
            lblCurrentPrivilegesValue.ForeColor = Color.FromArgb(133, 100, 4);
            lblCurrentPrivilegesValue.Location = new Point(7, 42);
            lblCurrentPrivilegesValue.Margin = new Padding(4, 0, 4, 0);
            lblCurrentPrivilegesValue.Name = "lblCurrentPrivilegesValue";
            lblCurrentPrivilegesValue.Size = new Size(714, 115);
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
            btnRevoke.Location = new Point(400, 792);
            btnRevoke.Margin = new Padding(4, 5, 4, 5);
            btnRevoke.Name = "btnRevoke";
            btnRevoke.Size = new Size(357, 58);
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
            btnGrant.Location = new Point(14, 792);
            btnGrant.Margin = new Padding(4, 5, 4, 5);
            btnGrant.Name = "btnGrant";
            btnGrant.Size = new Size(357, 58);
            btnGrant.TabIndex = 6;
            btnGrant.Text = "Grant Privileges";
            btnGrant.UseVisualStyleBackColor = false;
            btnGrant.Click += BtnGrant_Click;
            // 
            // chkGrantOptionPrivileges
            // 
            chkGrantOptionPrivileges.BorderStyle = BorderStyle.FixedSingle;
            chkGrantOptionPrivileges.CheckOnClick = true;
            chkGrantOptionPrivileges.FormattingEnabled = true;
            chkGrantOptionPrivileges.Location = new Point(14, 476);
            chkGrantOptionPrivileges.Margin = new Padding(4, 5, 4, 5);
            chkGrantOptionPrivileges.MultiColumn = true;
            chkGrantOptionPrivileges.Name = "chkGrantOptionPrivileges";
            chkGrantOptionPrivileges.Size = new Size(742, 86);
            chkGrantOptionPrivileges.TabIndex = 3;
            chkGrantOptionPrivileges.Visible = false;
            // 
            // chkWithGrantOption
            // 
            chkWithGrantOption.AutoSize = true;
            chkWithGrantOption.Location = new Point(14, 437);
            chkWithGrantOption.Margin = new Padding(4, 5, 4, 5);
            chkWithGrantOption.Name = "chkWithGrantOption";
            chkWithGrantOption.Size = new Size(184, 29);
            chkWithGrantOption.TabIndex = 5;
            chkWithGrantOption.Text = "With Grant Option";
            chkWithGrantOption.UseVisualStyleBackColor = true;
            chkWithGrantOption.CheckedChanged += ChkWithGrantOption_CheckedChanged;
            // 
            // flpPrivileges
            // 
            flpPrivileges.AutoScroll = true;
            flpPrivileges.BorderStyle = BorderStyle.FixedSingle;
            flpPrivileges.FlowDirection = FlowDirection.TopDown;
            flpPrivileges.Location = new Point(14, 58);
            flpPrivileges.Margin = new Padding(4, 5, 4, 5);
            flpPrivileges.Name = "flpPrivileges";
            flpPrivileges.Size = new Size(742, 370);
            flpPrivileges.TabIndex = 1;
            flpPrivileges.WrapContents = false;
            // 
            // lblPrivileges
            // 
            lblPrivileges.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblPrivileges.Location = new Point(14, 17);
            lblPrivileges.Margin = new Padding(4, 0, 4, 0);
            lblPrivileges.Name = "lblPrivileges";
            lblPrivileges.Size = new Size(357, 33);
            lblPrivileges.TabIndex = 0;
            lblPrivileges.Text = "Object-Level Privileges";
            // 
            // PrivilegeManagementPanel
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(pnlRight);
            Controls.Add(pnlLeft);
            Margin = new Padding(4, 5, 4, 5);
            Name = "PrivilegeManagementPanel";
            Size = new Size(1229, 917);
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
        private FlowLayoutPanel flpPrivileges;
        private CheckBox chkWithGrantOption;
        private CheckedListBox chkGrantOptionPrivileges;
        private Panel pnlCurrentPrivileges;
        private Label lblCurrentPrivilegesTitle;
        private Label lblCurrentPrivilegesValue;
        private Button btnGrant;
        private Button btnRevoke;
    }
}