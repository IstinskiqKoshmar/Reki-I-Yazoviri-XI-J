namespace RekiYazoviri.Domain.Entities;

public class Reservoir : IEntity
{
    public int Id { get; set; }

    public required string Name { get; set; }

    public required string Location { get; set; }

    public required string NearbyTown { get; set; }

    public decimal AreaSquareKm { get; set; }

    public decimal VolumeMillionCubicMeters { get; set; }

    public required string Purpose { get; set; }

    public required string FishTypes { get; set; }

    public bool IsFishingAllowed { get; set; }

    public required string TourismInfo { get; set; }
}
