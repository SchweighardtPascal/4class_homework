using System.Threading.Tasks;

using Base.Tools.CsvImport;

using Core.Entities;

using Microsoft.EntityFrameworkCore;

using Persistence;
using Xunit;

namespace UnitTest.Repository.Fixtures;

using System.Collections.Generic;
using System.Linq;

using Base.Core.Contracts;

public class RepositoryTestFixture : RepositoryTestFixtureBase<ApplicationDbContext>, IAsyncLifetime
{
    public async Task InitializeAsync()
    {
        //drop and recreate the test Db every time. 

        await InitializeDatabase();
    }

    public async Task DisposeAsync()
    {
        await Task.CompletedTask;
    }

    private async Task InitializeDatabase()
    {
        using (var dbContext = CreateDbContext())
        {
            await dbContext.Database.EnsureDeletedAsync();
            await dbContext.Database.MigrateAsync();

            await ImportDataAsync(dbContext);

            await dbContext.SaveChangesAsync();
        }
    }


    private async Task ImportDataAsync(ApplicationDbContext dbContext)
    {
        var sudokus = (await new CsvImport<Sudoku>().ReadAsync("Repository/TestData/Sudoku.csv")).ToDictionary(s => s.Id);
        var categories = (await new CsvImport<Category>().ReadAsync("Repository/TestData/Category.csv")).ToDictionary(l => l.Id);

        void SetIdNull<T>(IList<T> list) where T : IEntityObject
        {
            foreach (var item in list)
            {
                item.Id = 0;
            }
        }

        SetIdNull(sudokus.Values.ToList());
        SetIdNull(categories.Values.ToList());

        await dbContext.Set<Sudoku>().AddRangeAsync(sudokus.Values.ToList());
        await dbContext.Set<Category>().AddRangeAsync(categories.Values.ToList());

    }

    public override ApplicationDbContext CreateDbContext()
    {
        var connectString = @"Data Source = (LocalDB)\MSSQLLocalDB; Initial Catalog = Sudoku_Test; Integrated Security = True";

        var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();

        optionsBuilder.UseSqlServer(connectString, x => x.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.GetName().Name));

        return new ApplicationDbContext(optionsBuilder.Options);
    }
}