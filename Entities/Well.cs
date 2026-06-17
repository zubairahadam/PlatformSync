namespace PlatformSync.Entities;

public class Well : BaseEntity
{
    public int PlatformId { get; set; }
    public string? UniqueName { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public Platform? Platform { get; set; }

}
