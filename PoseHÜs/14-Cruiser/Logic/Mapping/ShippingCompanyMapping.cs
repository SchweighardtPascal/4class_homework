namespace Logic.Mapping;

using Logic.Entities;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public static class ShippingCompanyMapping
{
    public static void Map(this EntityTypeBuilder<ShippingCompany> entity)
    {
        entity.HasKey(e => e.Id);

        entity.HasMany(e => e.CruiseShips);

        entity.Property(e => e.Name).HasMaxLength(256).IsRequired();
        
        entity.HasIndex(e => e.Name).IsUnique();

        entity.Property(e => e.City).HasMaxLength(128);
        entity.Property(e => e.Plz).HasMaxLength(16);
        entity.Property(e => e.Street).HasMaxLength(128);
        entity.Property(e => e.StreetNo).HasMaxLength(16);

        entity.HasMany(e => e.CruiseShips)
            .WithOne(e => e.ShippingCompany)
            .HasForeignKey(e => e.ShippingCompanyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}