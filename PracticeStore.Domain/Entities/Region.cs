namespace ps.Entities;

public class Region : BaseEntity<int>
{
    public string Name { get; set; } = string.Empty;
    public int CountryId { get; set; }
    public Country? Country { get; set; }
}
