using System.Windows.Input;
using Parkin30.Models;
using Parkin30.Views;

namespace Parkin30.ViewModels;

public class WelcomeViewModel : ViewModelBase
{
    public bool IsGuest => !AppSession.IsLoggedIn;

    public ICommand GoToLoginCommand { get; }
    public ICommand GoToRegisterCommand { get; }
    public ICommand GoToFeedCommand { get; }

    public WelcomeViewModel()
    {
        GoToLoginCommand = new Command(async () => await Shell.Current.GoToAsync("//LoginView"));
        GoToRegisterCommand = new Command(async () => await Shell.Current.GoToAsync(nameof(RegisterView)));
        GoToFeedCommand = new Command(async () => await Shell.Current.GoToAsync("//FeedView"));

        AppSession.SessionChanged += () => OnPropertyChanged(nameof(IsGuest));
    }
}
