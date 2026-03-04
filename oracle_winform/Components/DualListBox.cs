using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Collections.Specialized;

namespace oracle_winform.Components
{
    public partial class DualListBox : UserControl
    {
        private ObservableCollection<string> _availableItems = new();
        private ObservableCollection<string> _assignedItems = new();

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public ObservableCollection<string> AvailableItems
        {
            get => _availableItems;
            set
            {
                if (_availableItems != null)
                {
                    _availableItems.CollectionChanged -= OnAvailableItemsChanged;
                }

                _availableItems = value;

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
                if (_assignedItems != null)
                {
                    _assignedItems.CollectionChanged -= OnAssignedItemsChanged;
                }

                _assignedItems = value;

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

        // ✅ NEW: Event to notify parent when items change
        public event EventHandler? ItemsChanged;

        public DualListBox()
        {
            InitializeComponent();
        }

        private void OnAvailableItemsChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            RefreshAvailable();
        }

        private void OnAssignedItemsChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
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
            
            // ✅ Notify parent of changes
            ItemsChanged?.Invoke(this, EventArgs.Empty);
        }

        private void BtnMoveLeft_Click(object? sender, EventArgs e)
        {
            var selectedItems = lstAssigned.SelectedItems.Cast<string>().ToList();
            
            foreach (var item in selectedItems)
            {
                AssignedItems.Remove(item);
                AvailableItems.Add(item);
            }
            
            // ✅ Notify parent of changes
            ItemsChanged?.Invoke(this, EventArgs.Empty);
        }

        private void RefreshAvailable()
        {
            if (lstAvailable.InvokeRequired)
            {
                lstAvailable.Invoke(() => RefreshAvailable());
                return;
            }

            lstAvailable.DataSource = null;
            lstAvailable.DataSource = AvailableItems;
        }

        private void RefreshAssigned()
        {
            if (lstAssigned.InvokeRequired)
            {
                lstAssigned.Invoke(() => RefreshAssigned());
                return;
            }

            lstAssigned.DataSource = null;
            lstAssigned.DataSource = AssignedItems;
        }

        /// <summary>
        /// Gets current state as two separate lists
        /// </summary>
        public (List<string> Available, List<string> Assigned) GetCurrentState()
        {
            return (AvailableItems.ToList(), AssignedItems.ToList());
        }
    }
}

