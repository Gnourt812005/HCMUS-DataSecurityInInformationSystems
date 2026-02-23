using CommunityToolkit.Mvvm.Input;
using System.Collections;
using System.Collections.ObjectModel;
using System.Diagnostics;

namespace oracle_access_control.Views.Components
{
    public partial class DualListBox : ContentView
    {
        public static readonly BindableProperty AvailableItemsProperty =
            BindableProperty.Create(nameof(AvailableItems), typeof(ObservableCollection<string>), typeof(DualListBox), new ObservableCollection<string>());

        public static readonly BindableProperty AssignedItemsProperty =
            BindableProperty.Create(nameof(AssignedItems), typeof(ObservableCollection<string>), typeof(DualListBox), new ObservableCollection<string>());

        public static readonly BindableProperty AvailableSelectedItemsProperty =
            BindableProperty.Create(nameof(AvailableSelectedItems), typeof(IList), typeof(DualListBox), null, BindingMode.TwoWay,
                propertyChanged: OnSelectedItemsChanged);

        public static readonly BindableProperty AssignedSelectedItemsProperty =
            BindableProperty.Create(nameof(AssignedSelectedItems), typeof(IList), typeof(DualListBox), null, BindingMode.TwoWay,
                propertyChanged: OnSelectedItemsChanged);

        public static readonly BindableProperty AvailableTitleProperty =
            BindableProperty.Create(nameof(AvailableTitle), typeof(string), typeof(DualListBox), "Available");

        public static readonly BindableProperty AssignedTitleProperty =
            BindableProperty.Create(nameof(AssignedTitle), typeof(string), typeof(DualListBox), "Assigned");

        public ObservableCollection<string> AvailableItems
        {
            get => (ObservableCollection<string>)GetValue(AvailableItemsProperty);
            set => SetValue(AvailableItemsProperty, value);
        }

        public ObservableCollection<string> AssignedItems
        {
            get => (ObservableCollection<string>)GetValue(AssignedItemsProperty);
            set => SetValue(AssignedItemsProperty, value);
        }

        public IList AvailableSelectedItems
        {
            get => (IList)GetValue(AvailableSelectedItemsProperty);
            set => SetValue(AvailableSelectedItemsProperty, value);
        }

        public IList AssignedSelectedItems
        {
            get => (IList)GetValue(AssignedSelectedItemsProperty);
            set => SetValue(AssignedSelectedItemsProperty, value);
        }

        public string AvailableTitle
        {
            get => (string)GetValue(AvailableTitleProperty);
            set => SetValue(AvailableTitleProperty, value);
        }

        public string AssignedTitle
        {
            get => (string)GetValue(AssignedTitleProperty);
            set => SetValue(AssignedTitleProperty, value);
        }

        public IRelayCommand MoveRightCommand { get; }
        public IRelayCommand MoveLeftCommand { get; }

        // Track current selections directly
        private readonly List<string> _currentAvailableSelection = new();
        private readonly List<string> _currentAssignedSelection = new();

        public DualListBox()
        {
            Debug.WriteLine("[DualListBox] Constructor - Creating commands");
            MoveRightCommand = new RelayCommand(OnMoveRight, CanMoveRight);
            MoveLeftCommand = new RelayCommand(OnMoveLeft, CanMoveLeft);

            Debug.WriteLine("[DualListBox] Constructor - Initializing component");
            InitializeComponent();

            Debug.WriteLine("[DualListBox] Constructor completed");
        }

        private void OnAvailableSelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            Debug.WriteLine($"[DualListBox] Available selection changed. Selected count: {e.CurrentSelection?.Count ?? 0}");

            // Store current selection
            _currentAvailableSelection.Clear();
            if (e.CurrentSelection != null)
            {
                foreach (var item in e.CurrentSelection)
                {
                    var strItem = item?.ToString() ?? string.Empty;
                    _currentAvailableSelection.Add(strItem);
                    Debug.WriteLine($"  - Selected: {strItem}");
                }
            }

            Debug.WriteLine($"[DualListBox] Stored selection count: {_currentAvailableSelection.Count}");
            MoveRightCommand.NotifyCanExecuteChanged();
        }

        private void OnAssignedSelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            Debug.WriteLine($"[DualListBox] Assigned selection changed. Selected count: {e.CurrentSelection?.Count ?? 0}");

            // Store current selection
            _currentAssignedSelection.Clear();
            if (e.CurrentSelection != null)
            {
                foreach (var item in e.CurrentSelection)
                {
                    var strItem = item?.ToString() ?? string.Empty;
                    _currentAssignedSelection.Add(strItem);
                    Debug.WriteLine($"  - Selected: {strItem}");
                }
            }

            Debug.WriteLine($"[DualListBox] Stored selection count: {_currentAssignedSelection.Count}");
            MoveLeftCommand.NotifyCanExecuteChanged();
        }

        private bool CanMoveRight()
        {
            var count = _currentAvailableSelection.Count;
            Debug.WriteLine($"[DualListBox] CanMoveRight? Selected items: {count}");
            return count > 0;
        }

        private bool CanMoveLeft()
        {
            var count = _currentAssignedSelection.Count;
            Debug.WriteLine($"[DualListBox] CanMoveLeft? Selected items: {count}");
            return count > 0;
        }

        private void OnMoveRight()
        {
            Debug.WriteLine("[DualListBox] OnMoveRight called");

            if (_currentAvailableSelection.Count == 0)
            {
                Debug.WriteLine("[DualListBox] No items selected to move right");
                return;
            }

            var itemsToMove = _currentAvailableSelection.ToList();
            Debug.WriteLine($"[DualListBox] Moving {itemsToMove.Count} items to right");

            foreach (var item in itemsToMove)
            {
                Debug.WriteLine($"  - Moving: {item}");
                AvailableItems.Remove(item);
                AssignedItems.Add(item);
            }

            _currentAvailableSelection.Clear();
            
            // Clear the CollectionView selection
            if (AvailableCollectionView?.SelectedItems != null)
            {
                AvailableCollectionView.SelectedItems.Clear();
            }

            MoveRightCommand.NotifyCanExecuteChanged();
            MoveLeftCommand.NotifyCanExecuteChanged();
            //((Command)MoveRightCommand).ChangeCanExecute();
            //((Command)MoveLeftCommand).ChangeCanExecute();
        }

        private void OnMoveLeft()
        {
            Debug.WriteLine("[DualListBox] OnMoveLeft called");

            if (_currentAssignedSelection.Count == 0)
            {
                Debug.WriteLine("[DualListBox] No items selected to move left");
                return;
            }

            var itemsToMove = _currentAssignedSelection.ToList();
            Debug.WriteLine($"[DualListBox] Moving {itemsToMove.Count} items to left");

            foreach (var item in itemsToMove)
            {
                Debug.WriteLine($"  - Moving: {item}");
                AssignedItems.Remove(item);
                AvailableItems.Add(item);
            }

            _currentAssignedSelection.Clear();
            
            // Clear the CollectionView selection
            if (AssignedCollectionView?.SelectedItems != null)
            {
                AssignedCollectionView.SelectedItems.Clear();
            }

            MoveRightCommand.NotifyCanExecuteChanged();
            MoveLeftCommand.NotifyCanExecuteChanged();
            //((Command)MoveRightCommand).ChangeCanExecute();
            //((Command)MoveLeftCommand).ChangeCanExecute();
        }

        private static void OnSelectedItemsChanged(BindableObject bindable, object oldValue, object newValue)
        {
            if (bindable is DualListBox dualListBox)
            {
                var newList = newValue as IList;
                Debug.WriteLine($"[DualListBox] OnSelectedItemsChanged. New count: {newList?.Count ?? 0}");

                dualListBox.MoveLeftCommand.NotifyCanExecuteChanged();
                dualListBox.MoveRightCommand.NotifyCanExecuteChanged();
                //((Command)dualListBox.MoveRightCommand).ChangeCanExecute();
                //((Command)dualListBox.MoveLeftCommand).ChangeCanExecute();
            }
        }
    }
}
