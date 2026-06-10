namespace Core.Entities;

using System;
using System.Collections.Generic;

using Base.Core.Entities;

public class Joke : EntityObject
{
    public          int          CategoryId  { get; set; }
    public          Category     Category    { get; set; } = null!;
    public          DateTime     Created     { get; set; }
    public required string       Description { get; set; }
    public          JokeType     JokeType    { get; set; }
    public          DateTime     Modified    { get; set; }
    public          List<Rating> Ratings     { get; set; } = [];
}