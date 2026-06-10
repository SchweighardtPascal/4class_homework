

using Microsoft.EntityFrameworkCore;

using Persistence.Mappings;

namespace Persistence;

using Base.Tools;

using System.Diagnostics;

using Core.Entities;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext() : base()
    {
        //We need this constructor for migration
    }

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            //We need this for migration
            var connectionString = ConfigurationHelper.GetConfiguration().Get("DefaultConnection", "ConnectionStrings");
            optionsBuilder.UseSqlServer(connectionString);
        }

        optionsBuilder.LogTo(message => Debug.WriteLine(message));
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Sudoku>(SudokuMapping.Map);
        modelBuilder.Entity<Category>(CategoryMapping.Map);
        base.OnModelCreating(modelBuilder);
    }
}