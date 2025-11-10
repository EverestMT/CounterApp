using System.Windows.Input;

namespace CounterApp.ViewModels;

public class AddCounterViewModel
{
    private readonly MainViewModel _mainViewModel;
    public string Name { get; set; }

    public event Action OnCounterAdded;

    public ICommand AddCommand => new Command(() =>
    {
        if (!string.IsNullOrWhiteSpace(Name))
        {
            _mainViewModel.AddCounter(Name, 0);  
            OnCounterAdded?.Invoke();
        }
    });

    public AddCounterViewModel(MainViewModel mainViewModel)
    {
        _mainViewModel = mainViewModel;
    }
}