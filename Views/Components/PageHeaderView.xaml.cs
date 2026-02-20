using CommunityToolkit.Mvvm.Input;

namespace oracle_access_control.Views.Components
{
    public partial class PageHeaderView : ContentView
    {
        public static readonly BindableProperty TitleProperty =
            BindableProperty.Create(nameof(Title), typeof(string), typeof(PageHeaderView), string.Empty);

        public static readonly BindableProperty SearchPlaceholderProperty =
            BindableProperty.Create(nameof(SearchPlaceholder), typeof(string), typeof(PageHeaderView), "Search...");

        public static readonly BindableProperty SearchTextProperty =
            BindableProperty.Create(nameof(SearchText), typeof(string), typeof(PageHeaderView), string.Empty, BindingMode.TwoWay);

        public static readonly BindableProperty CreateButtonTextProperty =
            BindableProperty.Create(nameof(CreateButtonText), typeof(string), typeof(PageHeaderView), "Create New");

        public static readonly BindableProperty CreateCommandProperty =
            BindableProperty.Create(nameof(CreateCommand), typeof(IRelayCommand), typeof(PageHeaderView), null);

        public static readonly BindableProperty SearchCommandProperty =
            BindableProperty.Create(nameof(SearchCommand), typeof(IRelayCommand), typeof(PageHeaderView), null);

        public string Title
        {
            get => (string)GetValue(TitleProperty);
            set => SetValue(TitleProperty, value);
        }

        public string SearchPlaceholder
        {
            get => (string)GetValue(SearchPlaceholderProperty);
            set => SetValue(SearchPlaceholderProperty, value);
        }

        public string SearchText
        {
            get => (string)GetValue(SearchTextProperty);
            set => SetValue(SearchTextProperty, value);
        }

        public string CreateButtonText
        {
            get => (string)GetValue(CreateButtonTextProperty);
            set => SetValue(CreateButtonTextProperty, value);
        }

        public IRelayCommand CreateCommand
        {
            get => (IRelayCommand)GetValue(CreateCommandProperty);
            set => SetValue(CreateCommandProperty, value);
        }

        public IRelayCommand SearchCommand
        {
            get => (IRelayCommand)GetValue(SearchCommandProperty);
            set => SetValue(SearchCommandProperty, value);
        }

        public PageHeaderView()
        {
            InitializeComponent();
        }
    }
}
