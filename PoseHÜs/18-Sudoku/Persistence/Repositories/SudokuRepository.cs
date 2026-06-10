namespace Persistence.Repositories;

using Base.Persistence;

using Core.Contracts;
using Core.Entities;

using Microsoft.EntityFrameworkCore;

public class SudokuRepository : GenericRepository<Sudoku>, ISudokuRepository
{
    public SudokuRepository(ApplicationDbContext context) : base(context)
    {
    }
}
