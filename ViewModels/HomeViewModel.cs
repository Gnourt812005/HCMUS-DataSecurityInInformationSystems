using oracle_access_control.Views;
using System.Windows.Input;

namespace oracle_access_control.ViewModels
{
    public class HomeViewModel : BaseViewModel
    {
        private readonly IServiceProvider _serviceProvider;
        private string _currentUser = "SYSTEM";
        private string _serviceName = "FREEPDB1";
        private string _selectedMenu = "Users";
        private View? _currentView;
        private View? _previousView;

        public HomeViewModel(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
            Title = "Oracle Security Manager";
            
            NavigateCommand = new Command<string>(OnNavigate);
            LogoutCommand = new Command(OnLogout);

            LoadInitialView();
        }

        public string CurrentUser
        {
            get => _currentUser;
            set => SetProperty(ref _currentUser, value);
        }

        public string ServiceName
        {
            get => _serviceName;
            set => SetProperty(ref _serviceName, value);
        }

        public string SelectedMenu
        {
            get => _selectedMenu;
            set => SetProperty(ref _selectedMenu, value);
        }

        public View? CurrentView
        {
            get => _currentView;
            set => SetProperty(ref _currentView, value);
        }

        public ICommand NavigateCommand { get; }
        public ICommand LogoutCommand { get; }

        private void LoadInitialView()
        {
            var usersPage = _serviceProvider.GetRequiredService<UsersPage>();
            CurrentView = usersPage;
            SelectedMenu = "Users";
        }

        private void OnNavigate(string menuItem)
        {
            SelectedMenu = menuItem;
            _previousView = null;

            switch (menuItem)
            {
                case "Users":
                    CurrentView = _serviceProvider.GetRequiredService<UsersPage>();
                    break;
                case "Roles":
                    CurrentView = _serviceProvider.GetRequiredService<RolesPage>();
                    break;
                case "Showcase":
                    CurrentView = _serviceProvider.GetRequiredService<ComponentShowcasePage>();
                    break;
                default:
                    break;
            }
        }

        public void ShowDetailView(View detailView, string title)
        {
            _previousView = CurrentView; // Store current view
            CurrentView = detailView;
            Title = title;
        }

        private void OnLogout()
        {
            Application.Current!.MainPage = _serviceProvider.GetRequiredService<LoginPage>();
        }

        public void SetConnectionInfo(string username, string serviceName)
        {
            CurrentUser = username;
            ServiceName = serviceName;
        }

        public void BackToPreviousView()
        {
            if (_previousView != null)
            {
                CurrentView = _previousView;
                _previousView = null;
                Title = "Oracle Security Manager";
            }
        }
    }
}
