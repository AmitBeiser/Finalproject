using System.Windows.Input;
using Parkin30.Models;
using Parkin30.Services;

namespace Parkin30.ViewModels;

public class RegisterViewModel : ViewModelBase
{
    private readonly IDatabaseService _dbService;

    private string _fullName = string.Empty;
    private string _userName = string.Empty;
    private string _email = string.Empty;
    private string _password = string.Empty;

    public string FullName
    {
        get => _fullName;
        set => SetProperty(ref _fullName, value);
    }

    public string UserName
    {
        get => _userName;
        set => SetProperty(ref _userName, value);
    }

    public string Email
    {
        get => _email;
        set => SetProperty(ref _email, value);
    }

    public string Password
    {
        get => _password;
        set => SetProperty(ref _password, value);
    }

    public ICommand RegisterCommand { get; }
    public ICommand BackToLoginCommand { get; }

    public RegisterViewModel(IDatabaseService dbService)
    {
        _dbService = dbService;
        RegisterCommand = new Command(async () => await RegisterAsync());
        BackToLoginCommand = new Command(async () => await Shell.Current.GoToAsync("//LoginView"));
    }

    private async Task RegisterAsync()
    {
        if (IsBusy)
            return;

        StatusMessage = string.Empty;
        IsError = false;

        if (string.IsNullOrWhiteSpace(FullName) ||
            string.IsNullOrWhiteSpace(UserName) ||
            string.IsNullOrWhiteSpace(Email) ||
            string.IsNullOrWhiteSpace(Password))
        {
            SetError("יש למלא את כל שדות החובה.");
            return;
        }

        if (!IsValidEmail(Email))
        {
            SetError("כתובת האימייל אינה תקינה.");
            return;
        }

        if (Password.Length < 4)
        {
            SetError("הסיסמה חייבת להכיל לפחות 4 תווים.");
            return;
        }

        IsBusy = true;
        try
        {
            if (await _dbService.DoesUserExistAsync(UserName))
            {
                SetError("שם המשתמש כבר קיים במערכת.");
                return;
            }

            if (await _dbService.DoesEmailExistAsync(Email))
            {
                SetError("כתובת האימייל כבר רשומה במערכת.");
                return;
            }

            var newUser = new User
            {
                FullName = FullName.Trim(),
                UserName = UserName.Trim(),
                Email = Email.Trim(),
                Password = Password,
                Role = "User"
            };

            bool created = await _dbService.RegisterUserAsync(newUser);
            if (!created)
            {
                SetError("הרשמה נכשלה. בדוק את הפרטים ונסה שוב.");
                return;
            }

            FullName = string.Empty;
            UserName = string.Empty;
            Email = string.Empty;
            Password = string.Empty;

            SetSuccess("ההרשמה הושלמה בהצלחה!");

            if (Shell.Current != null)
            {
                await Shell.Current.DisplayAlertAsync("הצלחה", "המשתמש נרשם בהצלחה. כעת אפשר להתחבר.", "אישור");
                await Shell.Current.GoToAsync("//LoginView");
            }
        }
        catch (Exception ex)
        {
            SetError($"שגיאה בהרשמה: {ex.Message}");
        }
        finally
        {
            IsBusy = false;
        }
    }
}