using System;
using System.Diagnostics;
using System.IO;
using System.Linq;

using Microsoft.EntityFrameworkCore;

using Core.Contracts;

using ImportConsoleApp;

using Microsoft.Extensions.Configuration;

using Persistence;

using Microsoft.Extensions.DependencyInjection;

using Base.Core;
using Base.Tools;
using Base.Tools.CsvImport;

using Core.Entities;

using ImportConsoleApp.ImportData;

var services = new ServiceCollection();
AppService.ServiceCollection = services;

var configuration = ConfigurationHelper.GetConfiguration();

var connectionString = configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

AppService.ServiceCollection = new ServiceCollection();
AppService.ServiceCollection
    .AddPersistence(connectionString)
    .AddTransient<ImportController>();

services.AddTransient<ImportController>();

AppService.BuildServiceProvider();

using (var scope = AppService.ServiceProvider!.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    {
        await context.Database.EnsureDeletedAsync();
        await context.Database.MigrateAsync();
        await context.Database.EnsureCreatedAsync();
    }
}

Console.WriteLine("Import Data");

foreach (var fullFileName in Directory.GetFiles("ImportData", "*.csv"))
{
    using (var scope = AppService.ServiceProvider!.CreateScope())
    {
        var csv = await new CsvImport<SudokuCsv>().ReadAsync(fullFileName);
            
        var stopwatch = new Stopwatch();
        stopwatch.Start();
        int count = 0;

        var uow = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
        
        var categoryDictionary = (await uow.CategoryRepository.GetAsync())
            .ToDictionary(c => c.Description);

        foreach (var group in csv.GroupBy(c => c.Category))
        {
            if (!categoryDictionary.TryGetValue(group.Key, out var category))
            {
                category = new Category
                {
                    Description = group.Key
                };
                
                await uow.CategoryRepository.AddAsync(category);
                categoryDictionary.Add(group.Key, category);
            }
            
            var sudokus = group.Select(g => new Sudoku
            {
                Content = g.Content,
                Description = g.Description,
                CategoryId = category.Id
            }).ToList();
            
            category.Sudokus.AddRange(sudokus);
            count += sudokus.Count;
        }
        
        
        await uow.SaveChangesAsync();

        stopwatch.Stop();
        Console.WriteLine($"Imported {fullFileName} / {count} in {stopwatch.Elapsed}");
    }
}

Console.WriteLine("done");