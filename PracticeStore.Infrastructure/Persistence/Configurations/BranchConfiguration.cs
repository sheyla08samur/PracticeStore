using ps.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ps.Configurations;

public class BranchConfiguration : IEntityTypeConfiguration<Branch>
{
    public void Configure(EntityTypeBuilder<Branch> builder)
    {
        builder.ToTable("branches");
        builder.HasKey(b => b.Id);

        builder.Property(b => b.NumberComercial)
               .IsRequired()
               .HasColumnType("varchar(50)");

        builder.Property(b => b.Address)
            .IsRequired()
            .HasColumnType("varchar(80)");

        builder.Property(b => b.Email)
            .IsRequired()
            .HasColumnType("varchar(80)");

        builder.Property(b => b.ContactName)
            .IsRequired()
            .HasColumnType("varchar(80)");

        builder.Property(b => b.Phone)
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
    public int CompanyId { get; set; }
    public Company? Company { get; set; }
    */