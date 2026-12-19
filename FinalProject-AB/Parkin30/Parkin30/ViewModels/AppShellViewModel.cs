using System.Windows.Input;
using Parkin30.Models;

namespace Parkin30.ViewModels;

// קובע אילו פריטים מוצגים בתפריט לפי ההרשאה: אורח, משתמש רשום או מנהל
public class AppShellViewModel : ViewModelBase
{
    public bool IsGuest => !AppSession.IsLoggedIn;
    public bool IsLoggedIn => AppSession.IsLoggedIn;
    public bool IsAdmin => AppSession.IsAdmin;
    public string UserText => AppSession.CurrentUser?.FullName ?? "אורח";

    public ICommand LogoutCommand { get; }

    public AppShellViewModel()
    {
        LogoutCommand = new Command(async () => await LogoutAsync());
        AppSession.SessionChanged += RefreshMenu;
    }

    private void RefreshMenu()
    {
        OnPropertyChanged(nameof(IsGuest));
        OnPropertyChanged(nameof(IsLoggedIn));
        OnPropertyChanged(nameof(IsAdmin));
        OnPropertyChanged(nameof(UserText));
    }

    private async Task LogoutAsync()
    {
        // קודם עוברים למסך פתוח לכולם ורק אז מסתירים את המסכים המוגנים
        await Shell.Current.GoToAsync("//WelcomeView");
        Shell.Current.FlyoutIsPresented = false;
        AppSession.CurrentUser = null;
    }
}
