using System.Windows.Input;

namespace oracle_access_control.Views.Components
{
    public partial class StatusBarView : ContentView
    {
        public static readonly BindableProperty TotalCountProperty =
            BindableProperty.Create(nameof(TotalCount), typeof(int), typeof(StatusBarView), 0);

        public static readonly BindableProperty EntityNameProperty =
            BindableProperty.Create(nameof(EntityName), typeof(string), typeof(StatusBarView), "Items");

        public static readonly BindableProperty CurrentPageProperty =
            BindableProperty.Create(nameof(CurrentPage), typeof(int), typeof(StatusBarView), 1);

        public static readonly BindableProperty TotalPagesProperty =
            BindableProperty.Create(nameof(TotalPages), typeof(int), typeof(StatusBarView), 1);

        public static readonly BindableProperty NextPageCommandProperty =
            BindableProperty.Create(nameof(NextPageCommand), typeof(ICommand), typeof(StatusBarView), null);

        public static readonly BindableProperty PreviousPageCommandProperty =
            BindableProperty.Create(nameof(PreviousPageCommand), typeof(ICommand), typeof(StatusBarView), null);

        public int TotalCount
        {
            get => (int)GetValue(TotalCountProperty);
            set => SetValue(TotalCountProperty, value);
        }

        public string EntityName
        {
            get => (string)GetValue(EntityNameProperty);
            set => SetValue(EntityNameProperty, value);
        }

        public int CurrentPage
        {
            get => (int)GetValue(CurrentPageProperty);
            set => SetValue(CurrentPageProperty, value);
        }

        public int TotalPages
        {
            get => (int)GetValue(TotalPagesProperty);
            set => SetValue(TotalPagesProperty, value);
        }

        public ICommand? NextPageCommand
        {
            get => (ICommand?)GetValue(NextPageCommandProperty);
            set => SetValue(NextPageCommandProperty, value);
        }

        public ICommand? PreviousPageCommand
        {
            get => (ICommand?)GetValue(PreviousPageCommandProperty);
            set => SetValue(PreviousPageCommandProperty, value);
        }

        public StatusBarView()
        {
            InitializeComponent();
        }
    }
}
