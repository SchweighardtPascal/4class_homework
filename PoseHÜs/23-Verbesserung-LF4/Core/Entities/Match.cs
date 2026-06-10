namespace Core.Entities;

using System;
using System.Collections.Generic;

using Base.Core.Entities;

public class Match : EntityObject
{
    public required string Tournament { get; set; }

    public required string PlayerA { get; set; }

    public required string PlayerB { get; set; }

    public DateOnly Date { get; set; }

    public MatchResult? Result { get; set; }

    public string? Remark { get; set; }

    public ICollection<Set> Sets { get; set; } = [];
}