namespace oracle_winform.Components
{
    partial class DualListBox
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
            lblAvailable = new Label();
            lstAvailable = new ListBox();
            btnMoveRight = new Button();
            btnMoveLeft = new Button();
            lblAssigned = new Label();
            lstAssigned = new ListBox();
            SuspendLayout();
            // 
            // lblAvailable
            // 
            lblAvailable.AutoSize = true;
            lblAvailable.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblAvailable.Location = new Point(10, 10);
            lblAvailable.Name = "lblAvailable";
            lblAvailable.Size = new Size(72, 19);
            lblAvailable.TabIndex = 0;
            lblAvailable.Text = "Available";
            // 
            // lstAvailable
            // 
            lstAvailable.FormattingEnabled = true;
            lstAvailable.Location = new Point(10, 35);
            lstAvailable.Name = "lstAvailable";
            lstAvailable.SelectionMode = SelectionMode.MultiExtended;
            lstAvailable.Size = new Size(200, 304);
            lstAvailable.TabIndex = 1;
            // 
            // btnMoveRight
            // 
            btnMoveRight.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMoveRight.Location = new Point(220, 120);
            btnMoveRight.Name = "btnMoveRight";
            btnMoveRight.Size = new Size(60, 40);
            btnMoveRight.TabIndex = 2;
            btnMoveRight.Text = "▶";
            btnMoveRight.UseVisualStyleBackColor = true;
            btnMoveRight.Click += BtnMoveRight_Click;
            // 
            // btnMoveLeft
            // 
            btnMoveLeft.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMoveLeft.Location = new Point(220, 170);
            btnMoveLeft.Name = "btnMoveLeft";
            btnMoveLeft.Size = new Size(60, 40);
            btnMoveLeft.TabIndex = 3;
            btnMoveLeft.Text = "◀";
            btnMoveLeft.UseVisualStyleBackColor = true;
            btnMoveLeft.Click += BtnMoveLeft_Click;
            // 
            // lblAssigned
            // 
            lblAssigned.AutoSize = true;
            lblAssigned.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblAssigned.Location = new Point(290, 10);
            lblAssigned.Name = "lblAssigned";
            lblAssigned.Size = new Size(69, 19);
            lblAssigned.TabIndex = 4;
            lblAssigned.Text = "Assigned";
            // 
            // lstAssigned
            // 
            lstAssigned.FormattingEnabled = true;
            lstAssigned.Location = new Point(290, 35);
            lstAssigned.Name = "lstAssigned";
            lstAssigned.SelectionMode = SelectionMode.MultiExtended;
            lstAssigned.Size = new Size(200, 304);
            lstAssigned.TabIndex = 5;
            // 
            // DualListBox
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(lstAssigned);
            Controls.Add(lblAssigned);
            Controls.Add(btnMoveLeft);
            Controls.Add(btnMoveRight);
            Controls.Add(lstAvailable);
            Controls.Add(lblAvailable);
            Name = "DualListBox";
            Size = new Size(500, 350);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblAvailable;
        private ListBox lstAvailable;
        private Button btnMoveRight;
        private Button btnMoveLeft;
        private Label lblAssigned;
        private ListBox lstAssigned;
    }
}