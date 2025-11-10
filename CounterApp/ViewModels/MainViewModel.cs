using CounterApp.Models;
using CounterApp.Services;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace CounterApp.ViewModels;

public class MainViewModel : INotifyPropertyChanged
{
    private readonly DataService _dataService;
    public ObservableCollection<CounterViewModel> Counters { get; } = new();

    public MainViewModel(DataService dataService)
    {
        _dataService = dataService;
        LoadCounters();
    }

    private async void LoadCounters()
    {
        var counters = await _dataService.LoadCountersAsync();
        foreach (var counter in counters)
        {
            Counters.Add(new CounterViewModel(counter, _dataService, counters));
        }
    }

    public async void AddCounter(string name, int initialValue)
    {
        var counter = new Counter { Name = name, Value = initialValue, InitialValue = initialValue };
        Counters.Add(new CounterViewModel(counter, _dataService, Counters.Select(vm => vm.Counter).ToList()));
        await _dataService.SaveCountersAsync(Counters.Select(vm => vm.Counter).ToList());
    }

    public ICommand SaveCommand => new Command(async () =>
    {
        await _dataService.SaveCountersAsync(Counters.Select(vm => vm.Counter).ToList());
    });

    public event PropertyChangedEventHandler PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}