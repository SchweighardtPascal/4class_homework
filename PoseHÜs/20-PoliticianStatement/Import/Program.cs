using System;
using System.Linq;

using Base.Tools.CsvImport;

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
    .AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connectionString))
    .AddScoped<IUnitOfWork, UnitOfWork>();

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

using (var scope = host.Services.CreateScope())
{
    var uow = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

    var statementsCsv = await new CsvImport<StatementCsv>().ReadAsync("ImportData/statements.txt");
    var categoryDict = (await uow.Categories.GetAsync())
        .ToDictionary(c => c.Description);

    var statements = statementsCsv.Select(statementCsv =>
    {
        if (!categoryDict.TryGetValue(statementCsv.Category, out var category))
        {
            category = new Category
            {
                Description = statementCsv.Category
            };
            
            categoryDict.Add(statementCsv.Category, category);
        }

        return new Statement
        {
            Category    = category,
            Created     = DateTime.UtcNow,
            Description = statementCsv.Statement,
            Politician  = statementCsv.Politician,
        };
    });
    
    await uow.Statements.AddRangeAsync(statements);
    await uow.SaveChangesAsync();
}

Console.WriteLine("done");