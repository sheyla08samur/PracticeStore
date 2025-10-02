namespace ps.Entities;

public class Country : BaseEntity<int>
{
    public string Name { get; set; } = string.Empty;

    public Country() { } //EF
    public Country(string name) { Name = name;  }
}