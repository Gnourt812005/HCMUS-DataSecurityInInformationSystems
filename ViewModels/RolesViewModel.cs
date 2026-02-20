using oracle_access_control.Models;
using oracle_access_control.Views;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace oracle_access_control.ViewModels
{
    public class RolesViewModel : BaseViewModel
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly HomeViewModel _homeViewModel;
        private ObservableCollection<Role> _roles = new();

        public ObservableCollection<Role> Roles
        {
            get => _roles;
            set => SetProperty(ref _roles, value);
        }

        public ICommand SelectRoleCommand { get; }

        public RolesViewModel(IServiceProvider serviceProvider, HomeViewModel homeViewModel)
        {
            Title = "Role Management";
            SelectRoleCommand = new Command<Role>(async (role) => await OnRoleSelected(role));
            LoadSampleData();
            _serviceProvider = serviceProvider;
            _homeViewModel = homeViewModel;
        }

        private async Task OnRoleSelected(Role role)
        {
            if (role == null)
                return;

            var detailViewModel = new RoleDetailViewModel
            {
                Role = role,
                HomeViewModel = _homeViewModel
            };
            var detailView = new RoleDetailPage(detailViewModel);

            _homeViewModel.ShowDetailView(detailView, "Role Detail");
        }

        private void LoadSampleData()
        {
            Roles = new ObservableCollection<Role>
            {
                new Role
                {
                    Name = "DBA",
                    GrantedUsers = 5,
                    Created = DateTime.Now.AddMonths(-6)
                },
                new Role
                {
                    Name = "CONNECT",
                    GrantedUsers = 12,
                    Created = DateTime.Now.AddMonths(-12)
                },
                new Role
                {
                    Name = "RESOURCE",
                    GrantedUsers = 8,
                    Created = DateTime.Now.AddMonths(-10)
                },
                new Role
                {
                    Name = "CUSTOM_ADMIN",
                    GrantedUsers = 3,
                    Created = DateTime.Now.AddMonths(-2)
                },
                new Role
                {
                    Name = "READ_ONLY",
                    GrantedUsers = 15,
                    Created = DateTime.Now.AddMonths(-8)
                }
            };
        }
    }
}