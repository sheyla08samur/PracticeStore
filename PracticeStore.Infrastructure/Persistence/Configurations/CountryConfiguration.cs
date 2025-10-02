using ps.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ps.Configurations;

public class CountryConfiguration : IEntityTypeConfiguration<Country>
{
    public void Configure(EntityTypeBuilder<Country> builder)
    {
        builder.ToTable("countries");
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Name)
               .IsRequired()
               .HasColumnType("varchar(50)");
    }
}
/*  
    public int CityId { get; set; }
    public City? City { get; set; }
    public int CompanyId { get; set; }
    public Company? Company { get; set; }
    */