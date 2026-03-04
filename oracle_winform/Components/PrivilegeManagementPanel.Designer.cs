namespace oracle_winform.Components
{
    partial class PrivilegeManagementPanel
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlLeft = new Panel();
            lblObjects = new Label();
            cboObjectType = new ComboBox();
            chkShowSystemObjects = new CheckBox();
            txtSearch = new TextBox();
            btnSearch = new Button();
            lstObjects = new ListBox();
            btnPrevious = new Button();
            lblPageInfo = new Label();
            btnNext = new Button();
            pnlRight = new Panel();
            lblPrivileges = new Label();
            chkPrivileges = new CheckedListBox();
            lblColumns = new Label();
            chkColumns = new CheckedListBox();
            chkWithGrantOption = new CheckBox();
            btnGrant = new Button();
            btnRevoke = new Button();
            pnlLeft.SuspendLayout();
            pnlRight.SuspendLayout();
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
            // lblObjects
            // 
            lblObjects.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblObjects.Location = new Point(10, 10);
            lblObjects.Name = "lblObjects";
            lblObjects.Size = new Size(280, 20);
            lblObjects.TabIndex = 0;
            lblObjects.Text = "Database Objects";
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
            // chkShowSystemObjects
            // 
            chkShowSystemObjects.AutoSize = true;
            chkShowSystemObjects.Location = new Point(220, 37);
            chkShowSystemObjects.Name = "chkShowSystemObjects";
            chkShowSystemObjects.Size = new Size(70, 19);
            chkShowSystemObjects.TabIndex = 2;
            chkShowSystemObjects.Text = "System";
            chkShowSystemObjects.UseVisualStyleBackColor = true;
            chkShowSystemObjects.CheckedChanged += ChkShowSystemObjects_CheckedChanged;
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
            // lstObjects
            // 
            lstObjects.FormattingEnabled = true;
            lstObjects.ItemHeight = 15;
            lstObjects.Location = new Point(10, 95);
            lstObjects.Name = "lstObjects";
            lstObjects.Size = new Size(280, 379);
            lstObjects.TabIndex = 5;
            lstObjects.SelectedIndexChanged += LstObjects_SelectedIndexChanged;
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
            // lblPageInfo
            // 
            lblPageInfo.Location = new Point(80, 485);
            lblPageInfo.Name = "lblPageInfo";
            lblPageInfo.Size = new Size(140, 25);
            lblPageInfo.TabIndex = 7;
            lblPageInfo.Text = "Page 1 / 1";
            lblPageInfo.TextAlign = ContentAlignment.MiddleCenter;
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
            // pnlRight
            // 
            pnlRight.BorderStyle = BorderStyle.FixedSingle;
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
            // lblPrivileges
            // 
            lblPrivileges.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblPrivileges.Location = new Point(10, 10);
            lblPrivileges.Name = "lblPrivileges";
            lblPrivileges.Size = new Size(250, 20);
            lblPrivileges.TabIndex = 0;
            lblPrivileges.Text = "Object-Level Privileges";
            // 
            // chkPrivileges
            // 
            chkPrivileges.CheckOnClick = true;
            chkPrivileges.FormattingEnabled = true;
            chkPrivileges.Location = new Point(10, 35);
            chkPrivileges.Name = "chkPrivileges";
            chkPrivileges.Size = new Size(250, 200);
            chkPrivileges.TabIndex = 1;
            chkPrivileges.ItemCheck += ChkPrivileges_ItemCheck;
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
            // chkColumns
            // 
            chkColumns.CheckOnClick = true;
            chkColumns.Enabled = false;
            chkColumns.FormattingEnabled = true;
            chkColumns.Location = new Point(270, 35);
            chkColumns.Name = "chkColumns";
            chkColumns.Size = new Size(260, 200);
            chkColumns.TabIndex = 3;
            // 
            // chkWithGrantOption
            // 
            chkWithGrantOption.AutoSize = true;
            chkWithGrantOption.Location = new Point(10, 250);
            chkWithGrantOption.Name = "chkWithGrantOption";
            chkWithGrantOption.Size = new Size(134, 19);
            chkWithGrantOption.TabIndex = 4;
            chkWithGrantOption.Text = "With Grant Option";
            chkWithGrantOption.UseVisualStyleBackColor = true;
            // 
            // btnGrant
            // 
            btnGrant.BackColor = Color.FromArgb(13, 110, 253);
            btnGrant.FlatAppearance.BorderSize = 0;
            btnGrant.FlatStyle = FlatStyle.Flat;
            btnGrant.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnGrant.ForeColor = Color.White;
            btnGrant.Location = new Point(10, 500);
            btnGrant.Name = "btnGrant";
            btnGrant.Size = new Size(250, 35);
            btnGrant.TabIndex = 5;
            btnGrant.Text = "Grant Privileges";
            btnGrant.UseVisualStyleBackColor = false;
            btnGrant.Click += BtnGrant_Click;
            // 
            // btnRevoke
            // 
            btnRevoke.BackColor = Color.FromArgb(220, 53, 69);
            btnRevoke.FlatAppearance.BorderSize = 0;
            btnRevoke.FlatStyle = FlatStyle.Flat;
            btnRevoke.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRevoke.ForeColor = Color.White;
            btnRevoke.Location = new Point(280, 500);
            btnRevoke.Name = "btnRevoke";
            btnRevoke.Size = new Size(250, 35);
            btnRevoke.TabIndex = 6;
            btnRevoke.Text = "Revoke Privileges";
            btnRevoke.UseVisualStyleBackColor = false;
            btnRevoke.Click += BtnRevoke_Click;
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
        private CheckBox chkWithGrantOption;
        private Button btnGrant;
        private Button btnRevoke;
    }
}