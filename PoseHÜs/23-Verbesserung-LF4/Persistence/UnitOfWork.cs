namespace Persistence;

using Base.Persistence;

using Core.Contracts;

public class UnitOfWork(
    ApplicationDbContext dBContext,
    IMatchRepository     matches) : BaseUnitOfWork(dBContext), IUnitOfWork
{
    public IMatchRepository Matches { get; } = matches;
}