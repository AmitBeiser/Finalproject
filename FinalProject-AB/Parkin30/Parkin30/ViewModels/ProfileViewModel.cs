using System.Windows.Input;
using Parkin30.Models;
using Parkin30.Services;

namespace Parkin30.ViewModels;

public class ProfileViewModel : ViewModelBase
{
    private readonly IDatabaseService _dbService;

    private string _userName = string.Empty;
    private string _fullName = string.Empty;
    private string _email = string.Empty;
    private string _currentPassword = string.Empty;
    private string _newPassword = string.Empty;
    private string _confirmPassword = string.Empty;

    public string UserName
    {
        get => _userName;
        set => SetProperty(ref _userName, value);
    }

    public string FullName
    {
        get => _fullName;
        set => SetProperty(ref _fullName, value);
    }

    public string Email
    {
        get => _email;
        set => SetProperty(ref _email, value);
    }

    public string CurrentPassword
    {
        get => _currentPassword;
        set => SetProperty(ref _currentPassword, value);
    }

    public string NewPassword
    {
        get => _newPassword;
        set => SetProperty(ref _newPassword, value);
    }

    public string ConfirmPassword
    {
        get => _confirmPassword;
        set => SetProperty(ref _confirmPassword, value);
    }

    public ICommand SaveDetailsCommand { get; }
    public ICommand ChangePasswordCommand { get; }

    public ProfileViewModel(IDatabaseService dbService)
    {
        _dbService = dbService;
        SaveDetailsCommand = new Command(async () => await SaveDetailsAsync());
        ChangePasswordCommand = new Command(async () => await ChangePasswordAsync());
    }

    public void LoadUser()
    {
        UserName = AppSession.CurrentUser?.UserName ?? string.Empty;
        FullName = AppSession.CurrentUser?.FullName ?? string.Empty;
        Email = AppSession.CurrentUser?.Email ?? string.Empty;
        ClearPasswords();
        StatusMessage = string.Empty;
    }

    private async Task SaveDetailsAsync()
    {
        var user = AppSession.CurrentUser;
        if (user == null)
            return;

        if (string.IsNullOrWhiteSpace(FullName) || string.IsNullOrWhiteSpace(Email))
        {
            SetError("יש למלא שם מלא ואימייל.");
            return;
        }

        if (!IsValidEmail(Email))
        {
            SetError("כתובת האימייל אינה תקינה.");
            return;
        }

        try
        {
            if (!await _dbService.UpdateUserDetailsAsync(user.UserId, FullName, Email))
            {
                SetError("כתובת האימייל כבר רשומה למשתמש אחר.");
                return;
            }

            user.FullName = FullName.Trim();
            user.Email = Email.Trim();
            AppSession.CurrentUser = user; // מעדכן את השם בתפריט
            SetSuccess("הפרטים עודכנו.");
        }
        catch (Exception ex)
        {
            SetError($"שגיאה בעדכון: {ex.Message}");
        }
    }

    private async Task ChangePasswordAsync()
    {
        var user = AppSession.CurrentUser;
        if (user == null)
            return;

        if (NewPassword.Length < 4)
        {
            SetError("הסיסמה החדשה חייבת להכיל לפחות 4 תווים.");
            return;
        }

        if (NewPassword != ConfirmPassword)
        {
            SetError("הסיסמה החדשה והאימות אינם זהים.");
            return;
        }

        try
        {
            if (!await _dbService.ChangePasswordAsync(user.UserId, CurrentPassword, NewPassword))
            {
                SetError("הסיסמה הנוכחית שגויה.");
                return;
            }

            user.Password = NewPassword;
            ClearPasswords();
            SetSuccess("הסיסמה שונתה.");
        }
        catch (Exception ex)
        {
            SetError($"שגיאה בשינוי הסיסמה: {ex.Message}");
        }
    }

    private void ClearPasswords()
    {
        CurrentPassword = string.Empty;
        NewPassword = string.Empty;
        ConfirmPassword = string.Empty;
    }
}
