namespace Core.Contracts;

using System.Collections.Generic;
using System.Threading.Tasks;

using Base.Core.Contracts;

using Core.Entities;
using Core.QueryResult;

public interface IMatchRepository : IGenericRepository<Match>
{
    Task<List<Match>> GetMatchesAsync(string? playerName, string? tournament);
    MatchResultDto?   ConvertMatch(Match?     match);

    Match ConvertMatchResultDto(MatchResultDto matchResultDto);

    Task<Match> AddMatchAsync(MatchResultDto    matchResult);
    Task        UpdateMatchAsync(MatchResultDto matchResult);
    Task        DeleteMatchAsync(int            matchId);
}