namespace Persistence;

using Base.Persistence;

using Core.Contracts;
using Core.Entities;
using Core.QueryResult;

using Microsoft.EntityFrameworkCore;

public class StatementRepository : GenericRepository<Statement>, IStatementRepository
{
    private readonly ApplicationDbContext _dbContext;

    public StatementRepository(ApplicationDbContext dbContext) : base(dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IList<StatementOverview>> GetStatementOverviewsAsync(int? categoryId)
    {
        var query = _dbContext.Statements
            .Include(statement => statement.Category)
            .Include(statement => statement.Ratings)
            .AsNoTracking().AsQueryable();
        
        if (categoryId != null)
        {
            return await query.Where(statement => statement.CategoryId == categoryId)
                .Select(statement => ToDto(statement)).ToListAsync();
        }
        
        return await query.Select(joke =>  ToDto(joke)).ToListAsync();
    }

    private static StatementOverview ToDto(Statement statement)
    {
        return new StatementOverview(
            statement.Id,
            statement.Description,
            statement.Politician,
            statement.Category.Description,
            AmountOfRatings(statement, 1),
            AmountOfRatings(statement, 2),
            AmountOfRatings(statement, 3),
            AmountOfRatings(statement, 4),
            AmountOfRatings(statement, 5)
        );
    }

    private static int AmountOfRatings(Statement statement, int rating) => statement.Ratings.Count(r => r.Rate == rating);

    
}