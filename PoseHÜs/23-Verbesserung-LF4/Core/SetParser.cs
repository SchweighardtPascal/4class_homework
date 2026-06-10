namespace Core;

using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

using Core.Entities;

public static partial class SetParser
{
    [GeneratedRegex(@"(\d+)-(\d+)(?:\((\d+)\))?")]
    private static partial Regex ScoreRegex();

    public static List<Set> ParseSets(ICollection<string> scores, ICollection<string> pbps)
    {
        return scores
            .Zip(pbps, (scorePart, pbpPart) => (scorePart, pbpPart))
            .Select((s,            i) => ParseSet(s.scorePart, s.pbpPart, i))
            .ToList();
    }

    private static Set ParseSet(string scorePart, string pbpPart, int index)
    {
        var scoreMatch = ScoreRegex().Match(scorePart);

        return new Set
        {
            No             = index + 1,
            ScoreA         = int.Parse(scoreMatch.Groups[1].Value),
            ScoreB         = int.Parse(scoreMatch.Groups[2].Value),
            TieBreakPoints = scoreMatch.Groups[3].Success ? int.Parse(scoreMatch.Groups[3].Value) : null,
            Games = pbpPart.Split(";")
                .Select((g, j) => new Game
                {
                    No    = j + 1,
                    Score = g
                }).ToList()
        };
    }
}