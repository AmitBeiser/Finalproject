using Parkin30.ViewModels;

namespace Parkin30.Views;

public partial class ContactView : ContentPage
{
    public ContactView(ContactViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
