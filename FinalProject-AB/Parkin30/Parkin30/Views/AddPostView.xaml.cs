using Parkin30.ViewModels;

namespace Parkin30.Views;

public partial class AddPostView : ContentPage
{
    public AddPostView(AddPostViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
