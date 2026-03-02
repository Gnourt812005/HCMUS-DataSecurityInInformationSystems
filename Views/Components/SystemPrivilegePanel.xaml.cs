using oracle_access_control.Models;
using System.Collections.ObjectModel;

namespace oracle_access_control.Views.Components
{
    public partial class SystemPrivilegePanel : ContentView
    {
        public static readonly BindableProperty SystemPrivilegesProperty =
            BindableProperty.Create(
                nameof(SystemPrivileges),
                typeof(ObservableCollection<SystemPrivilegeItem>),
                typeof(SystemPrivilegePanel),
                new ObservableCollection<SystemPrivilegeItem>());

        public ObservableCollection<SystemPrivilegeItem> SystemPrivileges
        {
            get => (ObservableCollection<SystemPrivilegeItem>)GetValue(SystemPrivilegesProperty);
            set => SetValue(SystemPrivilegesProperty, value);
        }

        public SystemPrivilegePanel()
        {
            InitializeComponent();
        }
    }
}
