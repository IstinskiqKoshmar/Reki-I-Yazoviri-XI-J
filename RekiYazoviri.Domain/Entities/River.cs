namespace RekiYazoviri.Domain.Entities;

public class River : IEntity
{
    public int Id { get; set; }

    public required string Name { get; set; }

    public required string Source { get; set; }

    public required string FlowsThroughCities { get; set; }

    public required string FlowsInto { get; set; }

    public decimal LengthKm { get; set; }

    public required string Region { get; set; }

    public required string WaterLevelStatus { get; set; }

    public required string Description { get; set; }
}
