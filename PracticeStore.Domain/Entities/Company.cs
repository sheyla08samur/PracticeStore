namespace ps.Entities;

public class Company : BaseEntity<int>
{
    public string Name { get; set; } = string.Empty;
    public int Niu { get; set; }
    public string Address { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int CityId { get; set; }
    public City? City { get; set; }

    public Company() { } //EF
    public Company(string name, int niu, string address, string email, int cityId)
    { Name = name; Niu = niu; Address = address; Email = email; CityId = cityId; }
}
