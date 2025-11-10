using CounterApp.Models;
using CounterApp.Services;
using System.Windows.Input;

namespace CounterApp.ViewModels;

public class CounterViewModel
{
    private readonly DataService _dataService;
    private readonly List<Counter> _allCounters;

    public Counter Counter { get; }

    public CounterViewModel(Counter counter, DataService dataService, List<Counter> allCounters)
    {
        Counter = counter;
        _dataService = dataService;
        _allCounters = allCounters;
    }

    public ICommand IncrementCommand => new Command(Increment);
    public ICommand DecrementCommand => new Command(Decrement);

    private void Increment()
    {
        Counter.Value++;
    }

    private void Decrement()
    {
        Counter.Value--;
    }
}
