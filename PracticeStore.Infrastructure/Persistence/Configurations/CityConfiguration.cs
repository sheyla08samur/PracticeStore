using ps.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ps.Configurations;

public class CityConfiguration : IEntityTypeConfiguration<City>
{
    public void Configure(EntityTypeBuilder<City> builder)
    {
        builder.ToTable("cities");
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Name)
               .IsRequired()
               .HasColumnType("varchar(50)");

        //builder.HasMany(p => p.Products)
        //    .WithOne(b => b.Brand)
        //    .HasForeignKey(p => p.BrandId)
        //    .OnDelete(DeleteBehavior.SetNull);
    }
}
/*  
    public int RegionId { get; set; }
    public Region? Region { get; set; }
    */