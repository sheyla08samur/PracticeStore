namespace ps.Entities;

public class Branch 
{
    public string NumberComercial { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string ContactName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public int CityId { get; set; }
    public City? City { get; set; }
    public int CompanyId { get; set; }
    public Company? Company { get; set; }
}