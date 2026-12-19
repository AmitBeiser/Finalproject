using Parkin30.ViewModels;

namespace Parkin30.Views;

public partial class MyVehiclesView : ContentPage
{
    private readonly MyVehiclesViewModel _vm;

    public MyVehiclesView(MyVehiclesViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.LoadVehiclesAsync();
    }
}
