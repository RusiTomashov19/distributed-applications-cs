namespace FishingManager.Models;

public class HomeViewModel
{
    public int WaterBodiesCount { get; set; }
    public int AnglersCount { get; set; }
    public int TripsCount { get; set; }
    public decimal TotalKg { get; set; }
    public List<FishingTrip> LatestTrips { get; set; } = new();
}