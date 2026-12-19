namespace Parkin30.Models;

// שומר בזיכרון מי המשתמש שמחובר עכשיו. כשאין משתמש מחובר, הגולש הוא אורח
public static class AppSession
{
    private static User? _currentUser;

    // מודיע לתפריט שהמשתמש התחלף, כדי שיציג רק מסכים מורשים
    public static event Action? SessionChanged;

    public static User? CurrentUser
    {
        get => _currentUser;
        set
        {
            _currentUser = value;
            SessionChanged?.Invoke();
        }
    }

    public static bool IsLoggedIn => CurrentUser != null;

    public static bool IsAdmin => CurrentUser != null && CurrentUser.Role == "Admin";
}
