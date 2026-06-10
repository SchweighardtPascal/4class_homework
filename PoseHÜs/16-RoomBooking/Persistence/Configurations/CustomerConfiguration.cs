namespace Persistence.Configurations;

using Core.Entities;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.HasKey(c => c.Id);
        
        builder.Property(c => c.FirstName)
            .IsRequired()
            .HasMaxLength(100);
        
        builder.Property(c => c.LastName)
            .IsRequired()
            .HasMaxLength(100);
        
        builder.Property(c => c.CreditCardNumber)
            .IsRequired()
            .HasMaxLength(24);
        
        builder.Property(c => c.Email)
            .IsRequired()
            .HasMaxLength(100);
    }
}