using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Collections.Specialized;

namespace oracle_winform.Components
{
    public partial class DualListBox : UserControl
    {
        private ListBox lstAvailable;
        private ListBox lstAssigned;
        private Button btnMoveRight;
        private Button btnMoveLeft;
        private Label lblAvailable;
        private Label lblAssigned;

        private ObservableCollection<string> _availableItems = new();
        private ObservableCollection<string> _assignedItems = new();

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public ObservableCollection<string> AvailableItems
        {
            get => _availableItems;
            set
            {
                // Unsubscribe from old collection
                if (_availableItems != null)
                {
                    _availableItems.CollectionChanged -= OnAvailableItemsChanged;
                }

                _availableItems = value;

                // Subscribe to new collection
                if (_availableItems != null)
                {
                    _availableItems.CollectionChanged += OnAvailableItemsChanged;
                    RefreshAvailable();
                }
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public ObservableCollection<string> AssignedItems
        {
            get => _assignedItems;
            set
            {
                // Unsubscribe from old collection
                if (_assignedItems != null)
                {
                    _assignedItems.CollectionChanged -= OnAssignedItemsChanged;
                }

                _assignedItems = value;

                // Subscribe to new collection
                if (_assignedItems != null)
                {
                    _assignedItems.CollectionChanged += OnAssignedItemsChanged;
                    RefreshAssigned();
                }
            }
        }

        private string _availableTitle = "Available";
        private string _assignedTitle = "Assigned";

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string AvailableTitle
        {
            get => _availableTitle;
            set
            {
                _availableTitle = value;
                if (lblAvailable != null)
                    lblAvailable.Text = value;
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string AssignedTitle
        {
            get => _assignedTitle;
            set
            {
                _assignedTitle = value;
                if (lblAssigned != null)
                    lblAssigned.Text = value;
            }
        }

        public DualListBox()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.lblAvailable = new Label();
            this.lstAvailable = new ListBox();
            this.btnMoveRight = new Button();
            this.btnMoveLeft = new Button();
            this.lblAssigned = new Label();
            this.lstAssigned = new ListBox();
            
            this.SuspendLayout();
            
            // 
            // lblAvailable
            // 
            this.lblAvailable.AutoSize = true;
            this.lblAvailable.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblAvailable.Location = new Point(10, 10);
            this.lblAvailable.Name = "lblAvailable";
            this.lblAvailable.Size = new Size(80, 19);
            this.lblAvailable.Text = _availableTitle;
            
            // 
            // lstAvailable
            // 
            this.lstAvailable.Location = new Point(10, 35);
            this.lstAvailable.Name = "lstAvailable";
            this.lstAvailable.SelectionMode = SelectionMode.MultiExtended;
            this.lstAvailable.Size = new Size(200, 300);
            
            // 
            // btnMoveRight
            // 
            this.btnMoveRight.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.btnMoveRight.Location = new Point(220, 120);
            this.btnMoveRight.Name = "btnMoveRight";
            this.btnMoveRight.Size = new Size(60, 40);
            this.btnMoveRight.Text = "Assign";
            this.btnMoveRight.Click += BtnMoveRight_Click;
            
            // 
            // btnMoveLeft
            // 
            this.btnMoveLeft.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.btnMoveLeft.Location = new Point(220, 170);
            this.btnMoveLeft.Name = "btnMoveLeft";
            this.btnMoveLeft.Size = new Size(60, 40);
            this.btnMoveLeft.Text = "Revoke";
            this.btnMoveLeft.Click += BtnMoveLeft_Click;
            
            // 
            // lblAssigned
            // 
            this.lblAssigned.AutoSize = true;
            this.lblAssigned.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblAssigned.Location = new Point(290, 10);
            this.lblAssigned.Name = "lblAssigned";
            this.lblAssigned.Size = new Size(80, 19);
            this.lblAssigned.Text = _assignedTitle;
            
            // 
            // lstAssigned
            // 
            this.lstAssigned.Location = new Point(290, 35);
            this.lstAssigned.Name = "lstAssigned";
            this.lstAssigned.SelectionMode = SelectionMode.MultiExtended;
            this.lstAssigned.Size = new Size(200, 300);
            
            // 
            // DualListBox
            // 
            this.Controls.Add(this.lblAvailable);
            this.Controls.Add(this.lstAvailable);
            this.Controls.Add(this.btnMoveRight);
            this.Controls.Add(this.btnMoveLeft);
            this.Controls.Add(this.lblAssigned);
            this.Controls.Add(this.lstAssigned);
            this.Name = "DualListBox";
            this.Size = new Size(500, 350);
            
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void OnAvailableItemsChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            RefreshAvailable();
        }

        private void OnAssignedItemsChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            RefreshAssigned();
        }

        private void SetupBindings()
        {
            // Initial setup - will be refreshed when collections are assigned
            RefreshAvailable();
            RefreshAssigned();
        }

        private void BtnMoveRight_Click(object? sender, EventArgs e)
        {
            var selectedItems = lstAvailable.SelectedItems.Cast<string>().ToList();
            
            foreach (var item in selectedItems)
            {
                AvailableItems.Remove(item);
                AssignedItems.Add(item);
            }
        }

        private void BtnMoveLeft_Click(object? sender, EventArgs e)
        {
            var selectedItems = lstAssigned.SelectedItems.Cast<string>().ToList();
            
            foreach (var item in selectedItems)
            {
                AssignedItems.Remove(item);
                AvailableItems.Add(item);
            }
        }

        private void RefreshAvailable()
        {
            lstAvailable.DataSource = null;
            lstAvailable.DataSource = AvailableItems;
        }

        private void RefreshAssigned()
        {
            lstAssigned.DataSource = null;
            lstAssigned.DataSource = AssignedItems;
        }
    }
}

