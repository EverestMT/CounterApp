using CounterApp.ViewModels;

namespace CounterApp.Views;

public partial class AddCounterPage : ContentPage
{
    public AddCounterPage(MainViewModel mainViewModel)
    {
        InitializeComponent();
        var viewModel = new AddCounterViewModel(mainViewModel);
        viewModel.OnCounterAdded += OnCounterAdded;  
        BindingContext = viewModel;
    }

    private async void OnCounterAdded()
    {
        await Navigation.PopModalAsync();  
    }

    private async void OnCancelClicked(object sender, EventArgs e)
    {
        await Navigation.PopModalAsync();
    }
}
