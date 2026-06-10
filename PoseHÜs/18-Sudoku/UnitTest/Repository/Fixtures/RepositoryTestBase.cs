using Microsoft.EntityFrameworkCore;

namespace UnitTest.Repository.Fixtures;

public class RepositoryTestBase<TDbContext> where TDbContext : DbContext
{
    protected RepositoryTestBase(RepositoryTestFixtureBase<TDbContext> testFixture)
    {
        TestFixture = testFixture;
    }

    public RepositoryTestFixtureBase<TDbContext> TestFixture { get; }
}