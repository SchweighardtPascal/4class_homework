using Core.Contracts;
using Core.Entities;

namespace Persistence;

using Base.Persistence;

using Core.QueryResult;

using Microsoft.EntityFrameworkCore;

public class JokeRepository : GenericRepository<Joke>, IJokeRepository
{
    private readonly ApplicationDbContext _dbContext;

    public JokeRepository(ApplicationDbContext dbContext) : base(dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IList<JokeOverview>> GetJokeOverviewsAsync(int? categoryId)
    {
        var query = _dbContext.Jokes
            .Include(joke => joke.Category)
            .Include(joke => joke.Ratings)
            .AsNoTracking().AsQueryable();
        
        if (categoryId != null)
        {
            return await query.Where(joke => joke.CategoryId == categoryId)
                .Select(joke => ToDto(joke)).ToListAsync();
        }
        
        return await query.Select(joke =>  ToDto(joke)).ToListAsync();
    }

    private static JokeOverview ToDto(Joke joke)
    {
        return new JokeOverview(
            joke.Id,
            joke.Description,
            joke.Category.Description,
            AmountOfRatings(joke, 1),
            AmountOfRatings(joke, 2),
            AmountOfRatings(joke, 3),
            AmountOfRatings(joke, 4),
            AmountOfRatings(joke, 5)
        );
    }

    private static int AmountOfRatings(Joke joke, int rating) => joke.Ratings.Count(r => r.Rate == rating);
}