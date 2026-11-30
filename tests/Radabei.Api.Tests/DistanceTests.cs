using Radabei.Api.Helpers;

namespace Radabei.Api.Tests;

public class DistanceTests
{
    // Soru 1: Dom'dan Bonn'a yaklaşık 25 km mi?
    [Fact]
    public void Km_KoelnDomToBonnHbf_IsAbout25Km()
    {
        var km = Distance.Km(50.9413, 6.9583, 50.7374, 7.0982);
        Assert.InRange(km, 24.5, 24.9);
    }

    // Soru 2: Dom'dan Dom'a 0 km mi?
    [Fact]
    public void Km_SamePoint_IsZero()
    {
        var km = Distance.Km(50.9413, 6.9583, 50.9413, 6.9583);
        Assert.Equal(0, km);
    }
}