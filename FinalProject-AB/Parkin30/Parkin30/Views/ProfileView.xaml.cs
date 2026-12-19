using Parkin30.ViewModels;

namespace Parkin30.Views;

public partial class ProfileView : ContentPage
{
    private readonly ProfileViewModel _vm;

    public ProfileView(ProfileViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = vm;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _vm.LoadUser();
    }
}
