namespace ps.Entities;

public class Company : BaseEntity<int>
{
    public string Name { get; set; } = string.Empty;
    public string Niu { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int CityId { get; set; }
    public City? City { get; set; }
}
