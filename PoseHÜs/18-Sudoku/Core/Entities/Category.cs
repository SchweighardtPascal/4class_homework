namespace Core.Entities;

using System.Collections.Generic;

using Base.Core.Entities;

public class Category : EntityObject
{
    public required string       Description { get; set; }
    public          List<Sudoku> Sudokus     { get; set; } = [];
}