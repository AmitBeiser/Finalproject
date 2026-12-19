using Parkin30.Models;

namespace Parkin30.Services;

public interface IDatabaseService
{
    Task InitializeAsync();

    // ניהול משתמשים
    Task<User?> GetUserAsync(string username);
    Task<bool> DoesUserExistAsync(string username);
    Task<bool> DoesEmailExistAsync(string email);
    Task<bool> RegisterUserAsync(User user);
    Task<User?> ValidateUserAsync(string usernameOrEmail, string password);

    // עדכון פרטים אישיים וסיסמה
    Task<bool> UpdateUserDetailsAsync(int userId, string fullName, string email);
    Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword);

    // פעולות מנהל
    Task<List<User>> GetUsersAsync();
    Task<int> UpdateUserRoleAsync(int userId, string role);
    Task<int> SetUserBlockedAsync(int userId, bool isBlocked);

    // פעולות CRUD לרכבים ושיוכים
    Task<List<Vehicle>> GetVehiclesForUserAsync(int userId);
    Task<Vehicle?> GetVehicleByLicensePlateAsync(string licensePlate);
    Task<int> SaveVehicleAsync(Vehicle vehicle);
    Task<int> DeleteVehicleAsync(Vehicle vehicle);
    Task<bool> LinkUserToVehicleAsync(int userId, int vehicleId);
    Task<int> UnlinkUserFromVehicleAsync(int userId, int vehicleId);
    Task RemoveVehicleFromUserAsync(int userId, Vehicle vehicle);

    // פעולות CRUD לדיווחי חניה (פוסטים)
    Task<List<Post>> GetPostsAsync();
    Task<int> SavePostAsync(Post post);
    Task<int> DeletePostAsync(Post post);
}