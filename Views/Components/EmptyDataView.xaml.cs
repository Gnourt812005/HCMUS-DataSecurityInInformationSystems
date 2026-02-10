namespace oracle_access_control.Views.Components
{
    public partial class EmptyDataView : ContentView
    {
        public static readonly BindableProperty IconProperty =
            BindableProperty.Create(nameof(Icon), typeof(string), typeof(EmptyDataView), "??");

        public static readonly BindableProperty MessageProperty =
            BindableProperty.Create(nameof(Message), typeof(string), typeof(EmptyDataView), "Empty Data");

        public static readonly BindableProperty SubMessageProperty =
            BindableProperty.Create(nameof(SubMessage), typeof(string), typeof(EmptyDataView), string.Empty);

        public string Icon
        {
            get => (string)GetValue(IconProperty);
            set => SetValue(IconProperty, value);
        }

        public string Message
        {
            get => (string)GetValue(MessageProperty);
            set => SetValue(MessageProperty, value);
        }

        public string SubMessage
        {
            get => (string)GetValue(SubMessageProperty);
            set => SetValue(SubMessageProperty, value);
        }

        public EmptyDataView()
        {
            InitializeComponent();
        }
    }
}
