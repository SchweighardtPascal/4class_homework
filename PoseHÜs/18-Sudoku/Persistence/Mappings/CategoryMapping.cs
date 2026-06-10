namespace Persistence.Mappings;

using Core.Entities;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public static class CategoryMapping
{
    public static void Map(this EntityTypeBuilder<Category> entity)
    {
        entity.HasKey(c => c.Id);
        
        entity.Property(c => c.Description)
            .IsRequired()
            .HasMaxLength(512)
            .IsUnicode();
        
        entity.HasIndex(c => c.Description).IsUnique();
        
        entity.HasMany(c => c.Sudokus)
            .WithOne(c => c.Category)
            .HasForeignKey(c => c.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}