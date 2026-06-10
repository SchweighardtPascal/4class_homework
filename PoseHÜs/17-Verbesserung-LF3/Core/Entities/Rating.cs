namespace Core.Entities;

using System.ComponentModel.DataAnnotations;

using Base.Core.Entities;

public class Rating : EntityObject
{
    public int  JokeId { get; set; }
    public Joke Joke   { get; set; } = null!;
    public          int    Rate     { get; set; }
    public required string Remark   { get; set; }
    public required string UserName { get; set; }
}