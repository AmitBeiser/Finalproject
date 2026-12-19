using SQLite;

namespace Parkin30.Models;

[Table("Vehicles")]
public class Vehicle
{
    [PrimaryKey, AutoIncrement]
    public int VehicleId { get; set; }

    [Unique, NotNull]
    public string LicensePlate { get; set; } = string.Empty;

    [NotNull]
    public string ModelName { get; set; } = string.Empty;

    public string? VehicleImagePath { get; set; }
}