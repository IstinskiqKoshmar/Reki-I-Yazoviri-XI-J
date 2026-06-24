namespace RekiYazoviri.Domain.Entities;

public class WaterAlert : IEntity
{
    public int Id { get; set; }

    public required string ObjectName { get; set; }

    public required string ObjectType { get; set; }

    public required string Region { get; set; }

    public required string AlertLevel { get; set; }

    public required string Message { get; set; }

    public DateTime IssuedAt { get; set; }

    public bool IsActive { get; set; }
}
