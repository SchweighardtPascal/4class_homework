namespace Core.Entities;

using System;
using System.Collections.Generic;

using Base.Core.Entities;

public class Statement : EntityObject
{
    public          int           CategoryId    { get; set; }
    public          Category      Category      { get; set; } = null!;
    public required string        Description   { get; set; }
    public required string        Politician    { get; set; }
    public          StatementType StatementType { get; set; }
    public          List<Rating>  Ratings       { get; set; } = [];
    public          DateTime      Created       { get; set; }
    public          DateTime?     Modified      { get; set; } = null;
}