namespace Persistence;

using Base.Persistence;

using Core.Contracts;

public class UnitOfWork : BaseUnitOfWork, IUnitOfWork
{
    public UnitOfWork(ApplicationDbContext dBContext) : base(dBContext)
    {
        Ratings    = new RatingRepository(dBContext);
        Categories = new CategoryRepository(dBContext);
        Jokes      = new JokeRepository(dBContext);
    }

    public ICategoryRepository Categories { get; }
    public IRatingRepository   Ratings    { get; }
    public IJokeRepository     Jokes      { get; }
}