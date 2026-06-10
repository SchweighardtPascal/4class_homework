using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configurations;

using Core.Entities;

public class JokeConfiguration : IEntityTypeConfiguration<Joke>
{
    public void Configure(EntityTypeBuilder<Joke> builder)
    {
        builder.HasKey(j => j.Id);

        builder.HasOne(j => j.Category)
            .WithMany(c => c.Jokes)
            .HasForeignKey(s => s.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(s => s.Ratings)
            .WithOne(c => c.Joke)
            .HasForeignKey(s => s.JokeId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(c => c.Description); // use varchar(max)

    }
}