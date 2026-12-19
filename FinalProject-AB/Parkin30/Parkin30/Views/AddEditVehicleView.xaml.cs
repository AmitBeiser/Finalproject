using Parkin30.ViewModels;

namespace Parkin30.Views;

public partial class AddEditVehicleView : ContentPage
{
    public AddEditVehicleView(AddEditVehicleViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
