using SQLite;

namespace Parkin30.Models;

[Table("Posts")]
public class Post
{
    [PrimaryKey, AutoIncrement]
    public int PostId { get; set; }

    [NotNull]
    public string Caption { get; set; } = string.Empty;

    public string ImagePath { get; set; } = string.Empty;

    [Indexed, NotNull]
    public string LicensePlate { get; set; } = string.Empty;

    [Indexed, NotNull]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Indexed, NotNull]
    public int UserId { get; set; }

    [Indexed]
    public int? VehicleId { get; set; }

    [Ignore]
    public string AuthorUserName { get; set; } = string.Empty;

    [Ignore]
    public string? LinkedVehicleModel { get; set; }

    // נקבע ב-FeedViewModel: רק הכותב או מנהל יכולים למחוק
    [Ignore]
    public bool CanDelete { get; set; }

    [Ignore]
    public string FormattedDate => CreatedAt.ToLocalTime().ToString("dd/MM/yyyy HH:mm");
}