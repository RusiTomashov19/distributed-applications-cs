using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FishingManager.Models;

public class WaterBody
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Region { get; set; } = string.Empty;

    [Required]
    public WaterBodyType Type { get; set; }

    [Range(0.1, 1000000)]
    public double AreaHectares { get; set; }

    [Column(TypeName = "decimal(6,2)")]
    [Range(0.1, 1000)]
    public decimal MaxDepthMeters { get; set; }

    public bool RequiresPermit { get; set; }

    [DataType(DataType.Date)]
    public DateTime EstablishedOn { get; set; }

    [MaxLength(1000)]
    public string? Description { get; set; }

    [MaxLength(260)]
    public string? ImagePath { get; set; }

    public ICollection<FishingTrip> FishingTrips { get; set; } = new List<FishingTrip>();
}