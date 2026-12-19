using Parkin30.ViewModels;

namespace Parkin30.Views;

public partial class RegisterView : ContentPage
{
    public RegisterView(RegisterViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}