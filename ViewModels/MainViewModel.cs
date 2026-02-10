using System.Windows.Input;

namespace oracle_access_control.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private int _count;
        private string _counterText = "Click me";
        private string _title = "Main Page";

        public MainViewModel()
        {
            Title = "Main Page";
            CounterCommand = new Command(OnCounterClicked);
        }

        public string CounterText
        {
            get => _counterText;
            set => SetProperty(ref _counterText, value);
        }

        public ICommand CounterCommand { get; }

        private void OnCounterClicked()
        {
            _count++;

            if (_count == 1)
                CounterText = $"Clicked {_count} time";
            else
                CounterText = $"Clicked {_count} times";

            Title = $"Main Page {_count}";
        }
    }
}
