namespace Radabei.Api.Models;
public class Business
{
    public int Id { get; set; }
    public String Name { get; set; } = string.Empty;

    public String Address { get; set; } = string.Empty;
    public String City { get; set; } = string.Empty;

    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public String? Phone { get; set; }
    public String? Website { get; set; }
    public BusinessType Type { get; set; }

}

public enum BusinessType
{
    Repair,
    Parts,
    RepairAndParts

}