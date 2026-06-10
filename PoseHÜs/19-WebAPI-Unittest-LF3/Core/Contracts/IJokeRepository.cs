namespace Core.Contracts;

using System.Collections.Generic;
using System.Threading.Tasks;

using Base.Core.Contracts;

using Core.Entities;
using Core.QueryResult;

public interface IJokeRepository : IGenericRepository<Joke>
{
    Task<IList<JokeOverview>> GetJokeOverviewsAsync(int? categoryId);
}