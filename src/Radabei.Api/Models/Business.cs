namespace Radabei.Api.Models;
public class Business
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;

    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public string? Phone { get; set; }
    public string? Website { get; set; }
    public BusinessType Type { get; set; }

}

public enum BusinessType
{
    Repair,
    Parts,
    RepairAndParts

}