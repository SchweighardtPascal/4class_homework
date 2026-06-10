using Core.Entities;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

using Persistence;

using System;
using System.IO;
using System.Linq;

using Core.Contracts;

var builder = Host.CreateApplicationBuilder(args);


var configuration = builder.Configuration;

var connectionString = configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connectionString));
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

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

    var lines = File.ReadAllLines("ImportData/jokes.txt");

    var categories = lines
        .GroupBy(line => line.Split(":")[0])
        .Select(category => new Category()
        {
            Description = category.ElementAt(0).Split(":")[1].Split("|")[0],
            Jokes = category.Skip(1).Select(line => new Joke() 
            { 
                Created = DateTime.UtcNow,
                JokeType = JokeType.Standard,
                Description = string.Join("", line
                    .Split(":")
                    .Skip(1)
                    .Select(x => string.Join("\n", x.Split("|"))))
            }).ToList()
        });
        

    await uow.Categories.AddRangeAsync(categories);
    await uow.SaveChangesAsync();
}



Console.WriteLine("done");