using CounterApp.ViewModels;
using CounterApp.Services;
namespace CounterApp.Views;
public partial class MainPage : ContentPage
{
    private MainViewModel _viewModel;
    public MainPage()
    {
        InitializeComponent();
        var dataService = new DataService();
        _viewModel = new MainViewModel(dataService);
        BindingContext = _viewModel;
    }
    private async void OnAddCounterClicked(object sender, EventArgs e)
    {
        await Navigation.PushModalAsync(new AddCounterPage(_viewModel));
    }
}
