using System.Windows.Input;

namespace oracle_access_control.Views.Components
{
    public partial class DetailPageHeaderView : ContentView
    {
        public static readonly BindableProperty EntityTypeProperty =
            BindableProperty.Create(nameof(EntityType), typeof(string), typeof(DetailPageHeaderView), string.Empty);

        public static readonly BindableProperty EntityNameProperty =
            BindableProperty.Create(nameof(EntityName), typeof(string), typeof(DetailPageHeaderView), string.Empty);

        public static readonly BindableProperty SaveCommandProperty =
            BindableProperty.Create(nameof(SaveCommand), typeof(ICommand), typeof(DetailPageHeaderView), null);

        public static readonly BindableProperty DeleteCommandProperty =
            BindableProperty.Create(nameof(DeleteCommand), typeof(ICommand), typeof(DetailPageHeaderView), null);

        public static readonly BindableProperty DeleteButtonTextProperty =
            BindableProperty.Create(nameof(DeleteButtonText), typeof(string), typeof(DetailPageHeaderView), "Drop");

        public string EntityType
        {
            get => (string)GetValue(EntityTypeProperty);
            set => SetValue(EntityTypeProperty, value);
        }

        public string EntityName
        {
            get => (string)GetValue(EntityNameProperty);
            set => SetValue(EntityNameProperty, value);
        }

        public ICommand SaveCommand
        {
            get => (ICommand)GetValue(SaveCommandProperty);
            set => SetValue(SaveCommandProperty, value);
        }

        public ICommand DeleteCommand
        {
            get => (ICommand)GetValue(DeleteCommandProperty);
            set => SetValue(DeleteCommandProperty, value);
        }

        public string DeleteButtonText
        {
            get => (string)GetValue(DeleteButtonTextProperty);
            set => SetValue(DeleteButtonTextProperty, value);
        }

        public DetailPageHeaderView()
        {
            InitializeComponent();
        }
    }
}
