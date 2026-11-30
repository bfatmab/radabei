using Radabei.Api.Models;

namespace Radabei.Api.Dtos;

// /nearby cevabı: dükkân bilgisi + kullanıcıya olan mesafe
public class NearbyBusinessResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public BusinessType Type { get; set; }
    public double DistanceKm { get; set; }   // ← yeni: hesaplanan mesafe
}