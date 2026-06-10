using Core.Contracts;

namespace Persistence;

using Base.Persistence;

using Microsoft.EntityFrameworkCore;

using Persistence.Repositories;

public class UnitOfWork : BaseUnitOfWork, IUnitOfWork
{
    public UnitOfWork(ApplicationDbContext dbContext, ISudokuRepository sudokuRepository, ICategoryRepository categoryRepository) : base(dbContext)
    {
        SudokuRepository = sudokuRepository;
        CategoryRepository = categoryRepository;
    }

    public ICategoryRepository CategoryRepository { get; }
    public ISudokuRepository   SudokuRepository   { get; }
}