/*--------------------------------------------------------------
 *				HTBLA-Leonding / Class: 4xHIF
 *--------------------------------------------------------------
 *              Musterlösung-HA
 *--------------------------------------------------------------
 * Description: EF Demo
 *--------------------------------------------------------------
 */

namespace Musicals.Db;

using System.IO;
using System.Reflection;

using Microsoft.EntityFrameworkCore;

using Musicals.Entities;

public class MusicalsDbContext : DbContext
{
    private static readonly string DbPath =
        Path.Join(
            Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location),
            "Musicals.db");

    private const string SqlServerConnectionString = "Server=localhost,1433;Database=Musicals;User Id=sa;Password=YourStrongPassword123!;TrustServerCertificate=True;";

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
    }
    
    public DbSet<Author>            Authors            { get; init; }
    public DbSet<Musical>           Musicals           { get; init; }
    public DbSet<Character>         Characters         { get; init; }
    public DbSet<MusicalAuthor>     MusicalAuthors     { get; init; }
    public DbSet<MusicalAuthorType> MusicalAuthorTypes { get; init; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(SqlServerConnectionString);
    }
}