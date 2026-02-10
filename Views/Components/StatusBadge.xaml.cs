namespace oracle_access_control.Views.Components
{
    public partial class StatusBadge : ContentView
    {
        public static readonly BindableProperty IsActiveProperty =
            BindableProperty.Create(nameof(IsActive), typeof(bool), typeof(StatusBadge), true);

        public static readonly BindableProperty ActiveTextProperty =
            BindableProperty.Create(nameof(ActiveText), typeof(string), typeof(StatusBadge), "Active");

        public static readonly BindableProperty InactiveTextProperty =
            BindableProperty.Create(nameof(InactiveText), typeof(string), typeof(StatusBadge), "Locked");

        public bool IsActive
        {
            get => (bool)GetValue(IsActiveProperty);
            set => SetValue(IsActiveProperty, value);
        }

        public string ActiveText
        {
            get => (string)GetValue(ActiveTextProperty);
            set => SetValue(ActiveTextProperty, value);
        }

        public string InactiveText
        {
            get => (string)GetValue(InactiveTextProperty);
            set => SetValue(InactiveTextProperty, value);
        }

        public StatusBadge()
        {
            InitializeComponent();
        }
    }
}
