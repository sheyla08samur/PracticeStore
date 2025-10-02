namespace ps.Entities;

public class Region : BaseEntity<int>
{
    public string Name { get; set; } = string.Empty;
    public int CountryId { get; set; }
    public Country? Country { get; set; }
    public Region() { } //EF
    public Region(string name, int CountryId) { Name = name; CountryId = countryId; }
}
