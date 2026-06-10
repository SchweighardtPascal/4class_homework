namespace Core.Contracts;

using Base.Core.Contracts;

public interface IUnitOfWork : IBaseUnitOfWork
{
    public IStatementRepository Statements { get; }
    public IRatingRepository    Ratings    { get; }
    public ICategoryRepository    Categories    { get; }
}