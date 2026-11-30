namespace Radabei.Api.Helpers;

// İki koordinat arası kuş uçuşu mesafeyi km olarak hesaplar (Haversine formülü)
public static class Distance
{
    private const double EarthRadiusKm = 6371; // Dünya'nın yarıçapı

    public static double Km(double lat1, double lon1, double lat2, double lon2)
    {
        // Dereceyi radyana çevir (Math.Sin/Cos radyan ister)
        double dLat = ToRadians(lat2 - lat1);
        double dLon = ToRadians(lon2 - lon1);

        // Haversine: Dünya yuvarlak olduğu için düz cetvel değil, küre üstü mesafe
        double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2)
                 + Math.Cos(ToRadians(lat1)) * Math.Cos(ToRadians(lat2))
                 * Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

        return 2 * EarthRadiusKm * Math.Asin(Math.Sqrt(a));
    }

    private static double ToRadians(double degrees) => degrees * Math.PI / 180;
}