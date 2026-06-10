namespace Persistence.Mappings;

using Core.Entities;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public static class SudokuMapping
{
    public static void Map(this EntityTypeBuilder<Sudoku> entity)
    {
        entity.HasKey(c => c.Id);

        entity.Property(s => s.Description)
            .HasMaxLength(4000)
            .IsUnicode();
        
        entity.Property(s => s.Content)
            .IsRequired()
            .HasMaxLength(1000)
            .IsUnicode(false);
        
        entity.Property(s => s.LastModified)
            .IsRequired()
            .HasDefaultValue(DateTime.UtcNow)
            .ValueGeneratedOnAddOrUpdate();
    }
}