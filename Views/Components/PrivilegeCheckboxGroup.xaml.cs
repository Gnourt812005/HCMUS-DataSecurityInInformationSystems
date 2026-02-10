using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace oracle_access_control.Views.Components
{
    public class PrivilegeItem : INotifyPropertyChanged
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

    public partial class PrivilegeCheckboxGroup : ContentView
    {
        public static readonly BindableProperty PrivilegesProperty =
            BindableProperty.Create(nameof(Privileges), typeof(ObservableCollection<PrivilegeItem>), typeof(PrivilegeCheckboxGroup), new ObservableCollection<PrivilegeItem>());

        public static readonly BindableProperty TitleProperty =
            BindableProperty.Create(nameof(Title), typeof(string), typeof(PrivilegeCheckboxGroup), "Object-Level Privileges");

        public static readonly BindableProperty PrivilegeChangedCommandProperty =
            BindableProperty.Create(nameof(PrivilegeChangedCommand), typeof(ICommand), typeof(PrivilegeCheckboxGroup), null);

        public ObservableCollection<PrivilegeItem> Privileges
        {
            get => (ObservableCollection<PrivilegeItem>)GetValue(PrivilegesProperty);
            set => SetValue(PrivilegesProperty, value);
        }

        public string Title
        {
            get => (string)GetValue(TitleProperty);
            set => SetValue(TitleProperty, value);
        }

        public ICommand PrivilegeChangedCommand
        {
            get => (ICommand)GetValue(PrivilegeChangedCommandProperty);
            set => SetValue(PrivilegeChangedCommandProperty, value);
        }

        public PrivilegeCheckboxGroup()
        {
            InitializeComponent();
        }
    }
}
