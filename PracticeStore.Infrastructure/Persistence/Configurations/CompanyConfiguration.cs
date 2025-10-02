using ps.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ps.Configurations;

public class CompanyConfiguration : IEntityTypeConfiguration<Company>
{
    public void Configure(EntityTypeBuilder<Company> builder)
    {
        builder.ToTable("companies");
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Name)
               .IsRequired()
               .HasColumnType("varchar(50)");

        builder.Property(c => c.Niu)
            .IsRequired()
            .HasColumnType("varchar(80)");

        builder.Property(c => c.Address)
            .IsRequired()
            .HasColumnType("varchar(80)");

        builder.Property(c => c.Email)
            .IsRequired()
            .HasColumnType("varchar(80)");

        //builder.HasMany(p => p.Products)
        //    .WithOne(b => b.Brand)
        //    .HasForeignKey(p => p.BrandId)
        //    .OnDelete(DeleteBehavior.SetNull);
    }
}
/*  
    public int CityId { get; set; }
    public City? City { get; set; }
    */