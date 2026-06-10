namespace Core.Entities;

using Base.Core.Entities;

public class Sudoku : EntityObject
{
    public int       CategoryId { get; set; }
    public Category? Category   { get; set; }
    
    public required string Content { get; set; }
    public string? Description { get; set; }
    
    public DateTime LastModified { get; }
}