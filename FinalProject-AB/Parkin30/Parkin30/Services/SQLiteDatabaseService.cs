using Parkin30.Models;
using SQLite;

namespace Parkin30.Services;

public class SQLiteDatabaseService : IDatabaseService
{
    private SQLiteAsyncConnection? _connection;
    private readonly SemaphoreSlim _initLock = new(1, 1);

    public async Task InitializeAsync()
    {
        if (_connection != null)
            return;

        await _initLock.WaitAsync();
        try
        {
            if (_connection != null)
                return;

            _connection = new SQLiteAsyncConnection(Constants.DatabasePath, Constants.Flags);

            await _connection.CreateTableAsync<User>();
            await _connection.CreateTableAsync<Vehicle>();
            await _connection.CreateTableAsync<UserVehicle>();
            await _connection.CreateTableAsync<Post>();

            await SeedInitialDataAsync();
        }
        finally
        {
            _initLock.Release();
        }
    }

    private async Task SeedInitialDataAsync()
    {
        int userCount = await _connection!.Table<User>().CountAsync();

        var admins = await _connection.QueryAsync<User>(
            "SELECT * FROM Users WHERE LOWER(UserName) = LOWER(?) LIMIT 1",
            "admin");
        var admin = admins.FirstOrDefault();

        if (admin == null)
        {
            admin = new User
            {
                FullName = "מנהל המערכת",
                UserName = "admin",
                Email = "admin@parkin.app",
                Password = "Admin123!",
                Role = "Admin"
            };
            await _connection.InsertAsync(admin);
        }

        if (userCount == 0)
        {
            var vehicle1 = new Vehicle
            {
                LicensePlate = "12-345-67",
                ModelName = "Toyota Corolla"
            };
            var vehicle2 = new Vehicle
            {
                LicensePlate = "98-765-43",
                ModelName = "Hyundai Ioniq 5"
            };
            await _connection.InsertAsync(vehicle1);
            await _connection.InsertAsync(vehicle2);

            await _connection.InsertAsync(new UserVehicle
            {
                UserId = admin.UserId,
                VehicleId = vehicle1.VehicleId
            });

            await _connection.InsertAsync(new Post
            {
                Caption = "חניה לדוגמה ברחוב אחוזה",
                LicensePlate = vehicle1.LicensePlate,
                UserId = admin.UserId,
                VehicleId = vehicle1.VehicleId,
                CreatedAt = DateTime.UtcNow.AddHours(-2)
            });

            await _connection.InsertAsync(new Post
            {
                Caption = "דיווח לדוגמה על רכב לא רשום",
                LicensePlate = "55-444-33",
                UserId = admin.UserId,
                VehicleId = null,
                CreatedAt = DateTime.UtcNow.AddMinutes(-30)
            });
        }
    }

    // ---------- משתמשים ----------

    public async Task<User?> GetUserAsync(string username)
    {
        await InitializeAsync();
        var users = await _connection!.QueryAsync<User>(
            "SELECT * FROM Users WHERE LOWER(UserName) = LOWER(?) LIMIT 1",
            username.Trim());
        return users.FirstOrDefault();
    }

    public async Task<bool> DoesUserExistAsync(string username)
    {
        return await GetUserAsync(username) != null;
    }

    public async Task<bool> DoesEmailExistAsync(string email)
    {
        await InitializeAsync();
        var users = await _connection!.QueryAsync<User>(
            "SELECT * FROM Users WHERE LOWER(Email) = LOWER(?) LIMIT 1",
            email.Trim());
        return users.Count > 0;
    }

    public async Task<bool> RegisterUserAsync(User user)
    {
        await InitializeAsync();

        user.FullName = user.FullName.Trim();
        user.UserName = user.UserName.Trim();
        user.Email = user.Email.Trim();

        if (string.IsNullOrWhiteSpace(user.Role))
            user.Role = "User";

        if (await DoesUserExistAsync(user.UserName) || await DoesEmailExistAsync(user.Email))
            return false;

        int rows = await _connection!.InsertAsync(user);
        return rows > 0;
    }

    public async Task<User?> ValidateUserAsync(string usernameOrEmail, string password)
    {
        await InitializeAsync();
        string trimmed = usernameOrEmail.Trim();
        var users = await _connection!.QueryAsync<User>(
            "SELECT * FROM Users WHERE (LOWER(UserName) = LOWER(?) OR LOWER(Email) = LOWER(?)) AND Password = ? LIMIT 1",
            trimmed, trimmed, password);
        return users.FirstOrDefault();
    }

    // מחזירה false אם האימייל כבר שייך למשתמש אחר
    public async Task<bool> UpdateUserDetailsAsync(int userId, string fullName, string email)
    {
        await InitializeAsync();

        int sameEmail = await _connection!.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM Users WHERE LOWER(Email) = LOWER(?) AND UserId <> ?",
            email.Trim(), userId);
        if (sameEmail > 0)
            return false;

        int rows = await _connection.ExecuteAsync(
            "UPDATE Users SET FullName = ?, Email = ? WHERE UserId = ?",
            fullName.Trim(), email.Trim(), userId);
        return rows > 0;
    }

    // העדכון מתבצע רק אם הסיסמה הנוכחית נכונה
    public async Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword)
    {
        await InitializeAsync();
        int rows = await _connection!.ExecuteAsync(
            "UPDATE Users SET Password = ? WHERE UserId = ? AND Password = ?",
            newPassword, userId, currentPassword);
        return rows > 0;
    }

    // ---------- פעולות מנהל ----------

    public async Task<List<User>> GetUsersAsync()
    {
        await InitializeAsync();
        return await _connection!.Table<User>().OrderBy(u => u.UserName).ToListAsync();
    }

    public async Task<int> UpdateUserRoleAsync(int userId, string role)
    {
        await InitializeAsync();
        return await _connection!.ExecuteAsync(
            "UPDATE Users SET Role = ? WHERE UserId = ?", role, userId);
    }

    public async Task<int> SetUserBlockedAsync(int userId, bool isBlocked)
    {
        await InitializeAsync();
        return await _connection!.ExecuteAsync(
            "UPDATE Users SET IsBlocked = ? WHERE UserId = ?", isBlocked, userId);
    }

    // ---------- רכבים ושיוכים ----------

    public async Task<List<Vehicle>> GetVehiclesForUserAsync(int userId)
    {
        await InitializeAsync();
        var links = await _connection!.Table<UserVehicle>()
            .Where(uv => uv.UserId == userId)
            .ToListAsync();

        if (links.Count == 0)
            return new List<Vehicle>();

        var vehicleIds = links.Select(l => l.VehicleId).ToHashSet();
        var allVehicles = await _connection.Table<Vehicle>().ToListAsync();
        return allVehicles.Where(v => vehicleIds.Contains(v.VehicleId)).ToList();
    }

    public async Task<Vehicle?> GetVehicleByLicensePlateAsync(string licensePlate)
    {
        await InitializeAsync();
        string normalized = licensePlate.Trim().ToUpper();
        return await _connection!.Table<Vehicle>()
            .Where(v => v.LicensePlate == normalized)
            .FirstOrDefaultAsync();
    }

    public async Task<int> SaveVehicleAsync(Vehicle vehicle)
    {
        await InitializeAsync();
        vehicle.LicensePlate = vehicle.LicensePlate.Trim().ToUpper();
        vehicle.ModelName = vehicle.ModelName.Trim();

        if (vehicle.VehicleId != 0)
            return await _connection!.UpdateAsync(vehicle);

        return await _connection!.InsertAsync(vehicle);
    }

    public async Task<int> DeleteVehicleAsync(Vehicle vehicle)
    {
        await InitializeAsync();

        await _connection!.ExecuteAsync(
            "DELETE FROM UserVehicles WHERE VehicleId = ?",
            vehicle.VehicleId);

        await _connection.ExecuteAsync(
            "UPDATE Posts SET VehicleId = NULL WHERE VehicleId = ?",
            vehicle.VehicleId);

        return await _connection.DeleteAsync(vehicle);
    }

    public async Task<bool> LinkUserToVehicleAsync(int userId, int vehicleId)
    {
        await InitializeAsync();

        var existing = await _connection!.Table<UserVehicle>()
            .Where(uv => uv.UserId == userId && uv.VehicleId == vehicleId)
            .FirstOrDefaultAsync();

        if (existing != null)
            return false;

        int rows = await _connection.InsertAsync(new UserVehicle
        {
            UserId = userId,
            VehicleId = vehicleId
        });
        return rows > 0;
    }

    public async Task<int> UnlinkUserFromVehicleAsync(int userId, int vehicleId)
    {
        await InitializeAsync();
        return await _connection!.ExecuteAsync(
            "DELETE FROM UserVehicles WHERE UserId = ? AND VehicleId = ?",
            userId, vehicleId);
    }

    // מסירה את הרכב מהמשתמש. הרכב עצמו נמחק רק אם לא נשארו לו שותפים
    public async Task RemoveVehicleFromUserAsync(int userId, Vehicle vehicle)
    {
        await UnlinkUserFromVehicleAsync(userId, vehicle.VehicleId);

        int owners = await _connection!.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM UserVehicles WHERE VehicleId = ?", vehicle.VehicleId);
        if (owners == 0)
            await DeleteVehicleAsync(vehicle);
    }

    // ---------- דיווחי חניה (פוסטים) ----------

    public async Task<List<Post>> GetPostsAsync()
    {
        await InitializeAsync();

        var posts = await _connection!.Table<Post>()
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();

        var users = await _connection.Table<User>().ToListAsync();
        var vehicles = await _connection.Table<Vehicle>().ToListAsync();

        var userDict = users.ToDictionary(u => u.UserId, u => u.UserName);
        var vehicleDict = vehicles.ToDictionary(v => v.VehicleId, v => v.ModelName);

        foreach (var post in posts)
        {
            post.AuthorUserName = userDict.TryGetValue(post.UserId, out var name) ? name : "Unknown";
            post.LinkedVehicleModel = post.VehicleId.HasValue && vehicleDict.TryGetValue(post.VehicleId.Value, out var model)
                ? model
                : null;
        }

        return posts;
    }

    public async Task<int> SavePostAsync(Post post)
    {
        await InitializeAsync();
        post.Caption = post.Caption.Trim();
        post.LicensePlate = post.LicensePlate.Trim().ToUpper();

        if (post.VehicleId == null && !string.IsNullOrEmpty(post.LicensePlate))
        {
            var matchedVehicle = await GetVehicleByLicensePlateAsync(post.LicensePlate);
            if (matchedVehicle != null)
                post.VehicleId = matchedVehicle.VehicleId;
        }

        if (post.PostId != 0)
            return await _connection!.UpdateAsync(post);

        if (post.CreatedAt == default)
            post.CreatedAt = DateTime.UtcNow;

        return await _connection!.InsertAsync(post);
    }

    public async Task<int> DeletePostAsync(Post post)
    {
        await InitializeAsync();
        return await _connection!.DeleteAsync(post);
    }
}