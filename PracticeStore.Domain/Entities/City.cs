namespace ps.Entities;

public class City : BaseEntity<int>
{
    public string Name { get; set; } = string.Empty;
    public int RegionId { get; set; }
    public Region? Region { get; set; }

    public City() { } //EF
    public City(string name, int regionId) { Name = name; RegionId = regionId; }
}
