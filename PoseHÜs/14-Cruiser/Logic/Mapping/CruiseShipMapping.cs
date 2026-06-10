namespace Logic.Mapping;

using Logic.Entities;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public static class CruiseShipMapping
{
    public static void Map(this EntityTypeBuilder<CruiseShip> entity)
    {
        entity.HasKey(e => e.Id);
        
        entity
            .Property(e => e.Name)
            .HasMaxLength(256)
            .IsRequired();

        entity.HasIndex(e => e.Name).IsUnique();

        entity.Property(e => e.Length).AsDecimal(5, 2);

        entity.Property(e => e.YearOfConstruction).AsDate().IsRequired();
    }
}