using System.Collections.ObjectModel;
using System.Windows.Input;
using Parkin30.Models;
using Parkin30.Services;

namespace Parkin30.ViewModels;

public class AdminViewModel : ViewModelBase
{
    private readonly IDatabaseService _dbService;

    public ObservableCollection<User> Users { get; } = new();

    public ICommand ToggleRoleCommand { get; }
    public ICommand ToggleBlockCommand { get; }

    public AdminViewModel(IDatabaseService dbService)
    {
        _dbService = dbService;
        ToggleRoleCommand = new Command<User>(async user => await UpdateUserAsync(user,
            () => _dbService.UpdateUserRoleAsync(user.UserId, user.IsAdmin ? "User" : "Admin")));
        ToggleBlockCommand = new Command<User>(async user => await UpdateUserAsync(user,
            () => _dbService.SetUserBlockedAsync(user.UserId, !user.IsBlocked)));
    }

    public async Task LoadUsersAsync()
    {
        Users.Clear();

        // בדיקת הרשאה נוספת, מעבר להסתרת המסך בתפריט
        if (!AppSession.IsAdmin)
        {
            SetError("המסך מיועד למנהלים בלבד.");
            return;
        }

        StatusMessage = string.Empty;
        try
        {
            foreach (var user in await _dbService.GetUsersAsync())
                Users.Add(user);
        }
        catch (Exception ex)
        {
            SetError($"שגיאה בטעינת המשתמשים: {ex.Message}");
        }
    }

    private async Task UpdateUserAsync(User user, Func<Task<int>> update)
    {
        if (!AppSession.IsAdmin)
            return;

        // מונע ממנהל לנעול את עצמו מחוץ למערכת
        if (user.UserId == AppSession.CurrentUser!.UserId)
        {
            SetError("אי אפשר לשנות את החשבון שלך.");
            return;
        }

        try
        {
            await update();
            await LoadUsersAsync();
            SetSuccess($"המשתמש {user.UserName} עודכן.");
        }
        catch (Exception ex)
        {
            SetError($"שגיאה בעדכון: {ex.Message}");
        }
    }
}
