namespace Core.Contracts;

using Base.Core.Contracts;

public interface IUnitOfWork : IBaseUnitOfWork
{
    ICategoryRepository CategoryRepository { get; }
    ISudokuRepository   SudokuRepository   { get; }
}