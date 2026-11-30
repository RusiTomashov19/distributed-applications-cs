using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FishingManager.Models;

public class FishingTrip
{
    public int Id { get; set; }

    [Required, MaxLength(120)]
    public string Title { get; set; } = string.Empty;

    [Required, DataType(DataType.Date)]
    public DateTime TripDate { get; set; }

    [Range(0.5, 72)]
    public double DurationHours { get; set; }

    [Required, MaxLength(60)]
    public string FishSpecies { get; set; } = string.Empty;

    [Range(0, 1000)]
    public int FishCount { get; set; }

    [Column(TypeName = "decimal(6,2)")]
    [Range(0, 5000)]
    public decimal TotalWeightKg { get; set; }

    [MaxLength(100)]
    public string? BaitUsed { get; set; }

    public bool IsCatchAndRelease { get; set; }

    [MaxLength(1000)]
    public string? Notes { get; set; }

    [MaxLength(260)]
    public string? PhotoPath { get; set; }

    [Required]
    public int AnglerId { get; set; }
    public Angler? Angler { get; set; }

    [Required]
    public int WaterBodyId { get; set; }
    public WaterBody? WaterBody { get; set; }
}