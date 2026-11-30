using System.ComponentModel.DataAnnotations;

namespace FishingManager.Models;

public class Angler
{
    public int Id { get; set; }

    [Required, MaxLength(50)]
    public string FirstName { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string LastName { get; set; } = string.Empty;

    [Required, MaxLength(100), EmailAddress]
    public string Email { get; set; } = string.Empty;

    [MaxLength(20), Phone]
    public string? Phone { get; set; }

    [Required, DataType(DataType.Date)]
    public DateTime BirthDate { get; set; }

    [Range(0, 80)]
    public int YearsOfExperience { get; set; }

    public bool HasLicense { get; set; }

    [MaxLength(30)]
    public string? LicenseNumber { get; set; }

    [Range(0, 100000)]
    public double TotalCatchKg { get; set; }

    [MaxLength(450)]
    public string? UserId { get; set; }
    [MaxLength(260)]
    public string? PhotoPath { get; set; }
    public ICollection<FishingTrip> FishingTrips { get; set; } = new List<FishingTrip>();
}