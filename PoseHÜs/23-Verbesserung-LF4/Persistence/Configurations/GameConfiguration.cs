namespace Persistence.Configurations;

using Base.Persistence;

using Core.Entities;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class GameConfiguration : IEntityTypeConfiguration<Game>
{
    public void Configure(EntityTypeBuilder<Game> builder)
    {
        builder.HasKey(g => g.Id);

        builder.Property(g => g.RowVersion).IsRowVersion();

        builder.Property(g => g.Score).AsRequiredText(200);

        builder.HasOne(g => g.Set)
            .WithMany(s => s.Games)
            .HasForeignKey(g => g.SetId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}