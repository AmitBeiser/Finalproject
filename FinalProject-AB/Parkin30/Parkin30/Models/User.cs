using SQLite;

namespace Parkin30.Models;

[Table("Users")]
public class User
{
    [PrimaryKey, AutoIncrement]
    public int UserId { get; set; }

    [NotNull]
    public string FullName { get; set; } = string.Empty;

    [Unique, NotNull]
    public string UserName { get; set; } = string.Empty;

    [Unique, NotNull]
    public string Email { get; set; } = string.Empty;

    [NotNull]
    public string Password { get; set; } = string.Empty;

    public string? ProfileImagePath { get; set; }

    [NotNull]
    public string Role { get; set; } = "User"; // User / Admin (אורח הוא מי שלא התחבר)

    // משתמש חסום נשאר במסד הנתונים אבל לא יכול להתחבר
    public bool IsBlocked { get; set; }

    [Ignore]
    public bool IsAdmin => Role == "Admin";

    // טקסטים לתצוגה במסך הניהול
    [Ignore]
    public string StatusText => (IsAdmin ? "מנהל" : "משתמש רשום") + (IsBlocked ? " | חסום" : " | פעיל");

    [Ignore]
    public string RoleButtonText => IsAdmin ? "הפוך למשתמש רגיל" : "הפוך למנהל";

    [Ignore]
    public string BlockButtonText => IsBlocked ? "בטל חסימה" : "חסום";
}