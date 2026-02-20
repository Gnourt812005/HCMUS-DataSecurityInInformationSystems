using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;

namespace oracle_access_control.Views.Components
{
    public partial class ColumnItem : ObservableObject
    {
        private string _name = string.Empty;
        private bool _isChecked;

        public string Name
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }

        public bool IsChecked
        {
            get => _isChecked;
            set => SetProperty(ref _isChecked, value);
        }
    }

    public partial class ColumnLevelPermissions : ContentView
    {
        public static readonly BindableProperty ColumnsProperty =
            BindableProperty.Create(nameof(Columns), typeof(ObservableCollection<ColumnItem>), typeof(ColumnLevelPermissions), new ObservableCollection<ColumnItem>());

        public static readonly BindableProperty IsEnabledProperty =
            BindableProperty.Create(nameof(IsEnabled), typeof(bool), typeof(ColumnLevelPermissions), false);

        public ObservableCollection<ColumnItem> Columns
        {
            get => (ObservableCollection<ColumnItem>)GetValue(ColumnsProperty);
            set => SetValue(ColumnsProperty, value);
        }

        public new bool IsEnabled
        {
            get => (bool)GetValue(IsEnabledProperty);
            set => SetValue(IsEnabledProperty, value);
        }

        public ColumnLevelPermissions()
        {
            InitializeComponent();
        }
    }
}
