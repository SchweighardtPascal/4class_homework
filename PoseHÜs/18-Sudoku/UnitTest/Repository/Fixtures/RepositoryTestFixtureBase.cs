using Microsoft.EntityFrameworkCore;

namespace UnitTest.Repository.Fixtures;

public abstract class RepositoryTestFixtureBase<TDbContext> where TDbContext : DbContext
{
    protected RepositoryTestFixtureBase()
    {
    }

    public abstract TDbContext CreateDbContext();
}