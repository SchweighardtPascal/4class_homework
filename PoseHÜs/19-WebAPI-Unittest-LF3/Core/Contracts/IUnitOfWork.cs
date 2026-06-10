namespace Core.Contracts;

using Base.Core.Contracts;

public interface IUnitOfWork : IBaseUnitOfWork
{
    public ICategoryRepository Categories { get; }
    public IJokeRepository     Jokes      { get; }
    public IRatingRepository   Ratings    { get; }
}