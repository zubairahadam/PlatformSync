namespace PlatformSync.Entities;

public class Platform : BaseEntity
{
    public string? UniqueName { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get;set; }
    public ICollection<Well> Wells { get; set; }
            = new List<Well>();
}
