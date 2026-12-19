using Parkin30.ViewModels;
using Parkin30.Views;

namespace Parkin30;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        BindingContext = new AppShellViewModel();

        // מסכים שנפתחים מתוך מסך אחר ולא מהתפריט
        Routing.RegisterRoute(nameof(RegisterView), typeof(RegisterView));
        Routing.RegisterRoute(nameof(AddEditVehicleView), typeof(AddEditVehicleView));
        Routing.RegisterRoute(nameof(AddPostView), typeof(AddPostView));
    }
}