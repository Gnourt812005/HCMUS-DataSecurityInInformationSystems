using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace oracle_access_control.Views.Components
{
    public class ColumnItem : INotifyPropertyChanged
    {
        private string _name = string.Empty;
        private bool _isChecked;

        public string Name
        {
            get => _name;
            set
            {
                if (_name != value)
                {
                    _name = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool IsChecked
        {
            get => _isChecked;
            set
            {
                if (_isChecked != value)
                {
                    _isChecked = value;
                    OnPropertyChanged();
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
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
