using Persistence;

using Xunit;

namespace UnitTest.Repository.Fixtures;

using Core.Contracts;

using Persistence.Repositories;

[CollectionDefinition(nameof(MyRepositoryTests))]
public class MyRepositoryTests : ICollectionFixture<RepositoryTestFixture>
{
    // This class has no code, and is never created. Its purpose is simply
    // to be the place to apply [CollectionDefinition] and all the
    // ICollectionFixture<> interfaces.
}

[Collection(nameof(MyRepositoryTests))]
public abstract class RepositoryTest : RepositoryTestBase<ApplicationDbContext>
{
    protected RepositoryTest(RepositoryTestFixture testFixture) : base(testFixture)
    {
    }

    protected IUnitOfWork GetUnitOfWork()
    {
        var context = TestFixture.CreateDbContext();
        var sudokuRepository = new SudokuRepository(context);
        var categoryRepository = new CategoryRepository(context);

        var uow = new UnitOfWork(context, sudokuRepository, categoryRepository);
        return uow;
    }
}