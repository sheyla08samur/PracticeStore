namespace ps.Entities;

public class Branch : BaseEntity<int>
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

    public Branch() { } // EF
    public Branch(string name, string address, string email, string ContactName, string phone, int cityId, int companyId)
    { NumberComercial = name; Address = address; Email = email; this.ContactName = ContactName; Phone = phone; CityId = cityId; CompanyId = companyId; }
}
