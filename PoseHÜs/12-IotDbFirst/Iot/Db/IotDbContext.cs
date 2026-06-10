/*--------------------------------------------------------------
 *				HTBLA-Leonding / Class: 1xHIF
 *--------------------------------------------------------------
 *              Musterlösung-HA
 *--------------------------------------------------------------
 * Description: EF Demo
 *--------------------------------------------------------------
 */

namespace Iot.Db;

using System.IO;
using System.Reflection;

using Iot.Entities;

using Microsoft.EntityFrameworkCore;

public class IotDbContext : DbContext
{
    public DbSet<Actor>           Actor           { get; set; }
    public DbSet<ActorType>       ActorType       { get; set; }
    public DbSet<Measurement>     Measurement     { get; set; }
    public DbSet<MeasurementType> MeasurementType { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        var path = Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)!, "Db", "Iot.db");
        optionsBuilder.UseSqlite($"Data Source={path}");
    }
}