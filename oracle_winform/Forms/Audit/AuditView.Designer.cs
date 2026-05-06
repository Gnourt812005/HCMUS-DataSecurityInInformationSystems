namespace oracle_winform.Forms.Audit
{
    partial class AuditView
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabAuditOptions = new System.Windows.Forms.TabPage();
            this.dgvAuditOpts = new System.Windows.Forms.DataGridView();
            this.tabAuditTrail = new System.Windows.Forms.TabPage();
            this.dgvAuditTrail = new System.Windows.Forms.DataGridView();
            this.tabFGAAudit = new System.Windows.Forms.TabPage();
            this.dgvFGAAudit = new System.Windows.Forms.DataGridView();
            this.pnlBottom = new System.Windows.Forms.Panel();
            this.btnPreviousPage = new System.Windows.Forms.Button();
            this.lblPageInfo = new System.Windows.Forms.Label();
            this.btnNextPage = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.tabControl.SuspendLayout();
            this.tabAuditOptions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAuditOpts)).BeginInit();
            this.tabAuditTrail.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAuditTrail)).BeginInit();
            this.tabFGAAudit.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFGAAudit)).BeginInit();
            this.pnlBottom.SuspendLayout();
            this.SuspendLayout();

            // tabControl
            this.tabControl.Controls.Add(this.tabAuditOptions);
            this.tabControl.Controls.Add(this.tabAuditTrail);
            this.tabControl.Controls.Add(this.tabFGAAudit);
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Location = new System.Drawing.Point(0, 0);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(1000, 600);
            this.tabControl.TabIndex = 0;

            // tabAuditOptions
            this.tabAuditOptions.Controls.Add(this.dgvAuditOpts);
            this.tabAuditOptions.Location = new System.Drawing.Point(4, 24);
            this.tabAuditOptions.Name = "tabAuditOptions";
            this.tabAuditOptions.Padding = new System.Windows.Forms.Padding(3);
            this.tabAuditOptions.Size = new System.Drawing.Size(992, 572);
            this.tabAuditOptions.TabIndex = 0;
            this.tabAuditOptions.Text = "Audit Options";
            this.tabAuditOptions.UseVisualStyleBackColor = true;

            // dgvAuditOpts
            this.dgvAuditOpts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dgvAuditOpts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvAuditOpts.Location = new System.Drawing.Point(3, 3);
            this.dgvAuditOpts.Name = "dgvAuditOpts";
            this.dgvAuditOpts.ReadOnly = true;
            this.dgvAuditOpts.Size = new System.Drawing.Size(986, 566);
            this.dgvAuditOpts.TabIndex = 0;

            // tabAuditTrail
            this.tabAuditTrail.Controls.Add(this.dgvAuditTrail);
            this.tabAuditTrail.Location = new System.Drawing.Point(4, 24);
            this.tabAuditTrail.Name = "tabAuditTrail";
            this.tabAuditTrail.Padding = new System.Windows.Forms.Padding(3);
            this.tabAuditTrail.Size = new System.Drawing.Size(992, 572);
            this.tabAuditTrail.TabIndex = 1;
            this.tabAuditTrail.Text = "Audit Trail";
            this.tabAuditTrail.UseVisualStyleBackColor = true;

            // dgvAuditTrail
            this.dgvAuditTrail.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dgvAuditTrail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvAuditTrail.Location = new System.Drawing.Point(3, 3);
            this.dgvAuditTrail.Name = "dgvAuditTrail";
            this.dgvAuditTrail.ReadOnly = true;
            this.dgvAuditTrail.Size = new System.Drawing.Size(986, 566);
            this.dgvAuditTrail.TabIndex = 0;

            // tabFGAAudit
            this.tabFGAAudit.Controls.Add(this.dgvFGAAudit);
            this.tabFGAAudit.Location = new System.Drawing.Point(4, 24);
            this.tabFGAAudit.Name = "tabFGAAudit";
            this.tabFGAAudit.Padding = new System.Windows.Forms.Padding(3);
            this.tabFGAAudit.Size = new System.Drawing.Size(992, 572);
            this.tabFGAAudit.TabIndex = 2;
            this.tabFGAAudit.Text = "FGA Audit";
            this.tabFGAAudit.UseVisualStyleBackColor = true;

            // dgvFGAAudit
            this.dgvFGAAudit.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dgvFGAAudit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvFGAAudit.Location = new System.Drawing.Point(3, 3);
            this.dgvFGAAudit.Name = "dgvFGAAudit";
            this.dgvFGAAudit.ReadOnly = true;
            this.dgvFGAAudit.Size = new System.Drawing.Size(986, 566);
            this.dgvFGAAudit.TabIndex = 0;

            // pnlBottom
            this.pnlBottom.Controls.Add(this.btnPreviousPage);
            this.pnlBottom.Controls.Add(this.lblPageInfo);
            this.pnlBottom.Controls.Add(this.btnNextPage);
            this.pnlBottom.Controls.Add(this.btnClose);
            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottom.Location = new System.Drawing.Point(0, 600);
            this.pnlBottom.Name = "pnlBottom";
            this.pnlBottom.Size = new System.Drawing.Size(1000, 50);
            this.pnlBottom.TabIndex = 1;

            // btnPreviousPage
            this.btnPreviousPage.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.btnPreviousPage.Location = new System.Drawing.Point(10, 10);
            this.btnPreviousPage.Name = "btnPreviousPage";
            this.btnPreviousPage.Size = new System.Drawing.Size(75, 30);
            this.btnPreviousPage.TabIndex = 0;
            this.btnPreviousPage.Text = "< Previous";
            this.btnPreviousPage.UseVisualStyleBackColor = true;
            this.btnPreviousPage.Click += new System.EventHandler(this.BtnPreviousPage_Click);

            // lblPageInfo
            this.lblPageInfo.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.lblPageInfo.Location = new System.Drawing.Point(100, 10);
            this.lblPageInfo.Name = "lblPageInfo";
            this.lblPageInfo.Size = new System.Drawing.Size(800, 30);
            this.lblPageInfo.TabIndex = 1;
            this.lblPageInfo.Text = "Page 1 / 1";
            this.lblPageInfo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // btnNextPage
            this.btnNextPage.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btnNextPage.Location = new System.Drawing.Point(915, 10);
            this.btnNextPage.Name = "btnNextPage";
            this.btnNextPage.Size = new System.Drawing.Size(75, 30);
            this.btnNextPage.TabIndex = 2;
            this.btnNextPage.Text = "Next >";
            this.btnNextPage.UseVisualStyleBackColor = true;
            this.btnNextPage.Click += new System.EventHandler(this.BtnNextPage_Click);

            //// btnClose
            //this.btnClose.Anchor = System.Windows.Forms.AnchorStyles.Right;
            //this.btnClose.Location = new System.Drawing.Point(900, 10);
            //this.btnClose.Name = "btnClose";
            //this.btnClose.Size = new System.Drawing.Size(75, 30);
            //this.btnClose.TabIndex = 0;
            //this.btnClose.Text = "Close";
            //this.btnClose.UseVisualStyleBackColor = true;
            //this.btnClose.Click += new System.EventHandler(this.BtnClose_Click);

            // AuditView
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 650);
            this.Controls.Add(this.tabControl);
            this.Controls.Add(this.pnlBottom);
            this.Name = "AuditView";
            this.Text = "Audit Management";
            this.tabControl.ResumeLayout(false);
            this.tabAuditOptions.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAuditOpts)).EndInit();
            this.tabAuditTrail.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAuditTrail)).EndInit();
            this.tabFGAAudit.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvFGAAudit)).EndInit();
            this.pnlBottom.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabAuditOptions;
        private System.Windows.Forms.TabPage tabAuditTrail;
        private System.Windows.Forms.DataGridView dgvAuditOpts;
        private System.Windows.Forms.DataGridView dgvAuditTrail;
        private System.Windows.Forms.TabPage tabFGAAudit;
        private System.Windows.Forms.DataGridView dgvFGAAudit;
        private System.Windows.Forms.Panel pnlBottom;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnPreviousPage;
        private System.Windows.Forms.Button btnNextPage;
        private System.Windows.Forms.Label lblPageInfo;
    }
}
