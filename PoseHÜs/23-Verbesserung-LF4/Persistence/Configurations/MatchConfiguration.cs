namespace Persistence.Configurations;

using Base.Persistence;

using Core.Entities;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class MatchConfiguration : IEntityTypeConfiguration<Match>
{
    public void Configure(EntityTypeBuilder<Match> builder)
    {
        builder.HasKey(m => m.Id);

        builder.Property(t => t.RowVersion).IsRowVersion();

        builder.Property(m => m.Tournament).AsRequiredText(200);

        builder.Property(m => m.PlayerA).AsRequiredText(200);
        builder.Property(m => m.PlayerB).AsRequiredText(200);

        builder.Property(m => m.Remark).AsText(200);
    }
}