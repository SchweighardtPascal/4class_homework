namespace Persistence.Configurations;

using Core.Entities;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class StatementConfiguration : IEntityTypeConfiguration<Statement>
{
    public void Configure(EntityTypeBuilder<Statement> builder)
    {
        builder.HasKey(s => s.Id);

        builder.Property(s => s.Description);
        
        builder.Property(s => s.Politician)
            .HasMaxLength(128);
        
        builder.HasOne(s => s.Category)
            .WithMany(c => c.Statements)
            .HasForeignKey(s => s.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.HasMany(s => s.Ratings)
            .WithOne(r => r.Statement)
            .HasForeignKey(r => r.StatementId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}