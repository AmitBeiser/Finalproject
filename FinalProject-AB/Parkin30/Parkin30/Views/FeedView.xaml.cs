using Parkin30.ViewModels;

namespace Parkin30.Views;

public partial class FeedView : ContentPage
{
    private readonly FeedViewModel _vm;

    public FeedView(FeedViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.LoadPostsAsync();
    }
}