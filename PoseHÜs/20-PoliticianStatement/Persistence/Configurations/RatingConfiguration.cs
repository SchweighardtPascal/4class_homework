namespace Persistence.Configurations;

using Core.Entities;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class RatingConfiguration : IEntityTypeConfiguration<Rating>
{
    public void Configure(EntityTypeBuilder<Rating> builder)
    {
        builder.HasKey(r => r.Id);
        
        builder.Property(r => r.Remark)
            .HasMaxLength(256);
        
        builder.Property(r => r.UserName)
            .HasMaxLength(64);
    }
}