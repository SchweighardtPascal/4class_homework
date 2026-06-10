namespace Logic.Mapping;

using Logic.Entities;

using Microsoft.EntityFrameworkCore.Metadata.Builders;

public static class ShipNameMapping
{
    public static void Map(this EntityTypeBuilder<ShipName> entity)
    {
        entity.HasKey(e => e.Id);
        
        entity
            .Property(e => e.Name)
            .HasMaxLength(256)
            .IsRequired();

        entity.HasIndex(e => new {e.Name, e.CruiseShipId}).IsUnique();

        entity.HasOne(e => e.CruiseShip)
            .WithMany()
            .HasForeignKey(e => e.CruiseShipId);
    }
}