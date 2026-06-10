using Core.Contracts;

using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

using NSubstitute;

namespace WebAPI.Tests;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    public IUnitOfWork UnitOfWork { get; } = Substitute.For<IUnitOfWork>();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            // Remove the real DbContext and UnitOfWork registrations
            var descriptors = services
                .Where(d => d.ServiceType == typeof(IUnitOfWork) ||
                            d.ServiceType.FullName != null &&
                            (d.ServiceType.FullName.Contains("DbContext") ||
                             d.ServiceType.FullName.Contains("ApplicationDbContext")))
                .ToList();

            foreach (var descriptor in descriptors)
            {
                services.Remove(descriptor);
            }

            // Register the mock UnitOfWork
            services.AddScoped<IUnitOfWork>(_ => UnitOfWork);
        });

        builder.UseEnvironment("Development");
    }
}
