namespace Core.Entities;

using System.Collections.Generic;

using Base.Core.Entities;

public class Set : EntityObject
{
    public int   MatchId { get; set; }
    public Match Match   { get; set; } = null!;

    public required int No { get; set; }

    public required int  ScoreA         { get; set; }
    public required int  ScoreB         { get; set; }
    public          int? TieBreakPoints { get; set; }

    public ICollection<Game> Games { get; set; } = [];
}