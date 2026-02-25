using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using oracle_access_control.Models;
using oracle_access_control.Views;
using System.Collections.ObjectModel;

namespace oracle_access_control.ViewModels
{
    public partial class RolesViewModel : BaseViewModel
    {
        [ObservableProperty]
        private ObservableCollection<Role> _roles = new();

        public RolesViewModel()
        {
            Title = "Role Management";
            LoadSampleData();
        }

        [RelayCommand]
        private async Task SelectRole(Role? role)
        {
            if (role == null)
                return;

            var navigationParameter = new Dictionary<string, object>
            {
                { "Role", role }
            };

            await Shell.Current.GoToAsync(nameof(RoleDetailPage), navigationParameter);
        }

        [RelayCommand]
        private async Task GoToCreateRole()
        {
            await Shell.Current.GoToAsync(nameof(CreateRolePage));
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
                    Created = DateTime.Now.AddMonths(-12),
                    HasPassword = true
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