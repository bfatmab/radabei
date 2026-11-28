using System.ComponentModel.DataAnnotations;
using Radabei.Api.Models;

namespace Radabei.Api.Dtos;

public class CreateBusinessRequest
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    [Required]
    [MaxLength(100)]
    public string Address { get; set; } = string.Empty;
    [Required]
    [MaxLength(100)]
    public string City { get; set; } = string.Empty;
    [Range(-90, 90)]
    public double Latitude { get; set; }
    [Range(-180, 180)]
    public double Longitude { get; set; }
    public string? Phone { get; set; }
    public string? Website { get; set; }
    public BusinessType Type { get; set; }

}
