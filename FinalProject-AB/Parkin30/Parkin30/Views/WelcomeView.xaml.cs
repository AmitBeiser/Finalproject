using Parkin30.ViewModels;

namespace Parkin30.Views;

public partial class WelcomeView : ContentPage
{
    public WelcomeView(WelcomeViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
