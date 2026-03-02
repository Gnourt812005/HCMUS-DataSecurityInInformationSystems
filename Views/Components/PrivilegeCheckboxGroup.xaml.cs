using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace oracle_access_control.Views.Components
{
    public partial class PrivilegeItem : ObservableObject
    {
        private string _name = string.Empty;
        private bool _isChecked;
        private bool _supportsColumnLevel;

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

        public bool SupportsColumnLevel
        {
            get => _supportsColumnLevel;
            set => SetProperty(ref _supportsColumnLevel, value);
        }
    }

    public partial class PrivilegeCheckboxGroup : ContentView
    {
        public static readonly BindableProperty PrivilegesProperty =
            BindableProperty.Create(nameof(Privileges), typeof(ObservableCollection<PrivilegeItem>), typeof(PrivilegeCheckboxGroup), new ObservableCollection<PrivilegeItem>());

        public static readonly BindableProperty TitleProperty =
            BindableProperty.Create(nameof(Title), typeof(string), typeof(PrivilegeCheckboxGroup), "Object-Level Privileges");

        public static readonly BindableProperty PrivilegeChangedCommandProperty =
            BindableProperty.Create(nameof(PrivilegeChangedCommand), typeof(IRelayCommand), typeof(PrivilegeCheckboxGroup), null);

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

        public IRelayCommand PrivilegeChangedCommand
        {
            get => (IRelayCommand)GetValue(PrivilegeChangedCommandProperty);
            set => SetValue(PrivilegeChangedCommandProperty, value);
        }

        public PrivilegeCheckboxGroup()
        {
            InitializeComponent();
        }
    }
}
