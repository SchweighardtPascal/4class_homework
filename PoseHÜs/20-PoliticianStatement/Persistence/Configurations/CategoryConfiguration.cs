namespace Persistence.Configurations;

using Core.Entities;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.HasKey(c => c.Id);
        
        builder.HasIndex(c => c.Description)
            .IsUnique();

        builder.Property(c => c.Description)
            .HasMaxLength(128);
    }
}