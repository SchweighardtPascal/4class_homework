namespace Core.QueryResult;

using System;
using System.Collections.Generic;

using Core.Entities;

public record MatchResultDto(
    int                 Id,
    string              Tournament,
    string              PlayerA,
    string              PlayerB,
    DateOnly            Date,
    MatchResult?        Result,
    string?             Remark,
    ICollection<string> SetResults,
    ICollection<string> GameResults
);