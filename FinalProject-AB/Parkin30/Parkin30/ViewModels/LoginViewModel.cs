using System.Windows.Input;
using Parkin30.Models;
using Parkin30.Services;
using Parkin30.Views;

namespace Parkin30.ViewModels;

public class LoginViewModel : ViewModelBase
{
    private readonly IDatabaseService _dbService;

    private string _identifier = string.Empty;
    private string _password = string.Empty;
    private string _errorMessage = string.Empty;

    public string Identifier
    {
        get => _identifier;
        set => SetProperty(ref _identifier, value);
    }

    public string Password
    {
        get => _password;
        set => SetProperty(ref _password, value);
    }

    public string ErrorMessage
    {
        get => _errorMessage;
        set
        {
            if (SetProperty(ref _errorMessage, value))
                OnPropertyChanged(nameof(HasError));
        }
    }

    public bool HasError => !string.IsNullOrEmpty(ErrorMessage);

    public ICommand LoginCommand { get; }
    public ICommand GoToRegisterCommand { get; }

    public LoginViewModel(IDatabaseService dbService)
    {
        _dbService = dbService;
        LoginCommand = new Command(async () => await LoginAsync());
        GoToRegisterCommand = new Command(async () => await GoToRegisterAsync());
    }

    private async Task LoginAsync()
    {
        if (IsBusy)
            return;

        ErrorMessage = string.Empty;

        if (string.IsNullOrWhiteSpace(Identifier) || string.IsNullOrWhiteSpace(Password))
        {
            ErrorMessage = "יש להזין שם משתמש (או אימייל) וסיסמה.";
            return;
        }

        IsBusy = true;
        try
        {
            var user = await _dbService.ValidateUserAsync(Identifier, Password);
            if (user == null)
            {
                ErrorMessage = "שם המשתמש/אימייל או הסיסמה שגויים.";
                return;
            }

            if (user.IsBlocked)
            {
                ErrorMessage = "המשתמש נחסם על ידי מנהל המערכת.";
                return;
            }

            AppSession.CurrentUser = user;
            Password = string.Empty;
            ErrorMessage = string.Empty;

            await Shell.Current.GoToAsync("//FeedView");
        }
        catch (Exception ex)
        {
            ErrorMessage = $"שגיאה בהתחברות: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task GoToRegisterAsync()
    {
        ErrorMessage = string.Empty;
        await Shell.Current.GoToAsync(nameof(RegisterView));
    }
}