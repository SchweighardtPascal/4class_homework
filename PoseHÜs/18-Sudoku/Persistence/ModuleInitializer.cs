namespace Persistence;

using Core.Contracts;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

using Persistence.Repositories;

public static class ModuleInitializer
{
    public static IServiceCollection AddPersistence(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(connectionString));
        
        services.AddScoped<IUnitOfWork, UnitOfWork>()
          .AddTransient<ISudokuRepository, SudokuRepository>()
          .AddTransient<ICategoryRepository, CategoryRepository>();
        
        return services;
    }
}