using ps.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ps.Configurations;

public class RegionConfiguration : IEntityTypeConfiguration<Region>
{
    public void Configure(EntityTypeBuilder<Region> builder)
    {
        builder.ToTable("regions");
        builder.HasKey(b => b.Id);

        builder.Property(b => b.Name)
               .IsRequired()
               .HasColumnType("varchar(50)");

        //builder.HasMany(p => p.Products)
        //    .WithOne(b => b.Brand)
        //    .HasForeignKey(p => p.BrandId)
        //    .OnDelete(DeleteBehavior.SetNull);
    }
}
/*  
    public int CountryId { get; set; }
    public Country? Country { get; set; }
    */