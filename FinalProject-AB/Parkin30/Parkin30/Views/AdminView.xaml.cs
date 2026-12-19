using Parkin30.ViewModels;

namespace Parkin30.Views;

public partial class AdminView : ContentPage
{
    private readonly AdminViewModel _vm;

    public AdminView(AdminViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.LoadUsersAsync();
    }
}
