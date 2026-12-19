using SQLite;

namespace Parkin30.Models;

[Table("UserVehicles")]
public class UserVehicle
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Indexed(Name = "UX_UserVehicle", Order = 1, Unique = true), NotNull]
    public int UserId { get; set; }

    [Indexed(Name = "UX_UserVehicle", Order = 2, Unique = true), NotNull]
    public int VehicleId { get; set; }
}