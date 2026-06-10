using System;
using System.IO;
using System.Linq;

using Base.Core;
using Base.Tools.CsvImport;

using Core;
using Core.Contracts;
using Core.Entities;

using Import.ImportData;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

using Persistence;

var builder = Host.CreateApplicationBuilder(args);


var configuration = builder.Configuration;

var connectionString = configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services
    .AddDbContext<ApplicationDbContext>(options =>
        options.UseSqlServer(connectionString))
    .AddScoped<IUnitOfWork, UnitOfWork>()
    .AddAssemblyIncludingInternals(name => name.EndsWith("Repository"), ServiceLifetime.Transient, typeof(ApplicationDbContext).Assembly);

var host = builder.Build();

Console.WriteLine("Migrate Database");

using (var scope = host.Services.CreateScope())
{
    var uow = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
    //await uow.DeleteDatabaseAsync();
    //await uow.CreateDatabaseAsync();
    await uow.MigrateDatabaseAsync();
}

Console.WriteLine("Import Data");

var count = 0;

foreach (var filename in Directory.GetFiles("ImportData"))
{
    using var scope = host.Services.CreateScope();
    var       uow   = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
        
    count++;
    Console.WriteLine($"Importing file {count}: {filename}");

    var games = await new CsvImport<MatchCsv> { ListSeparatorChar = ',' }.ReadAsync(filename);

    using var transaction = await uow.BeginTransactionAsync();
        
    var matches = games.Select(game => new Match
    {
        Tournament = game.tny_name,
        Date       = game.date,
        PlayerA    = game.server1,
        PlayerB    = game.server2,
        Result     = game.winner == 1 ? MatchResult.WonA : MatchResult.WonB,
        Sets       = SetParser.ParseSets(game.score.Split(" "), game.pbp.Split("."))
    });
        
    await uow.Matches.AddRangeAsync(matches);
    await transaction.CommitTransactionAsync();
}

Console.WriteLine("done");