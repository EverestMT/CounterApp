using System.ComponentModel;
using System.Runtime.CompilerServices;
namespace CounterApp.Models;
public class Counter : INotifyPropertyChanged
{
    private string _name;
    private int _value;
    private int _initialValue;
    public string Name
    {
        get => _name;
        set { _name = value; OnPropertyChanged(); }
    }
    public int Value
    {
        get => _value;
        set { _value = value; OnPropertyChanged(); }
    }
    public int InitialValue
    {
        get => _initialValue;
        set { _initialValue = value; OnPropertyChanged(); }
    }
    public event PropertyChangedEventHandler PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}