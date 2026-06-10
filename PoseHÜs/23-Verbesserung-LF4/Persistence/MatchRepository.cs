namespace Persistence;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using Base.Persistence;

using Core;
using Core.Contracts;
using Core.Entities;
using Core.QueryResult;

using Microsoft.EntityFrameworkCore;

public class MatchRepository(ApplicationDbContext dbContext) : GenericRepository<Match>(dbContext), IMatchRepository
{
    public async Task<List<Match>> GetMatchesAsync(string? playerName, string? tournament)
    {
        var query = dbContext.Matches.AsNoTracking()
            .Include(m => m.Sets)
            .ThenInclude(s => s.Games)
            .AsQueryable();

        if (playerName != null) query = query.Where(m => m.PlayerA == playerName || m.PlayerB == playerName);

        if (tournament != null) query = query.Where(m => m.Tournament == tournament);

        return await query.ToListAsync();
    }

    public MatchResultDto? ConvertMatch(Match? match)
    {
        if (match == null) return null;

        return new MatchResultDto(
            match.Id,
            match.Tournament,
            match.PlayerA,
            match.PlayerB,
            match.Date,
            match.Result,
            match.Remark,
            match.Sets.Select(s =>
            {
                var tiebreaks = s.TieBreakPoints != null ? $"({s.TieBreakPoints})" : "";
                return $"{s.ScoreA}-{s.ScoreB}{tiebreaks}";
            }).ToList(),
            match.Sets.Select(s => string.Join(";", s.Games.Select(g => g.Score))).ToList()
        );
    }

    public Match ConvertMatchResultDto(MatchResultDto matchResultDto)
    {
        return new Match
        {
            Tournament = matchResultDto.Tournament,
            PlayerA    = matchResultDto.PlayerA,
            PlayerB    = matchResultDto.PlayerB,
            Date       = matchResultDto.Date,
            Result     = matchResultDto.Result,
            Remark     = matchResultDto.Remark,
            Sets       = SetParser.ParseSets(matchResultDto.SetResults, matchResultDto.GameResults)
        };
    }

    public async Task<Match> AddMatchAsync(MatchResultDto matchResultDto)
    {
        var entity = ConvertMatchResultDto(matchResultDto);
        return (await AddAsync(entity)).Entity;
    }

    public async Task UpdateMatchAsync(MatchResultDto matchResultDto)
    {
        var entity         = ConvertMatchResultDto(matchResultDto);
        var existingEntity = await GetByIdAsync(matchResultDto.Id);

        if (existingEntity == null) throw new ArgumentException("Match not found");

        existingEntity.Tournament = entity.Tournament;
        existingEntity.PlayerA    = entity.PlayerA;
        existingEntity.PlayerB    = entity.PlayerB;
        existingEntity.Date       = entity.Date;
        existingEntity.Result     = entity.Result;
        existingEntity.Remark     = entity.Remark;
        existingEntity.Sets       = entity.Sets;
    }

    public async Task DeleteMatchAsync(int matchId)
    {
        var match = await GetByIdAsync(matchId, nameof(Set), nameof(Set.Games));

        if (match == null) throw new ArgumentException("Match not found");

        dbContext.RemoveRange(match.Sets.SelectMany(s => s.Games));
        dbContext.RemoveRange(match.Sets);
        Remove(match);
    }
}