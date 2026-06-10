namespace Core.Entities;

using Base.Core.Entities;

public class Game : EntityObject
{
    public required int    No    { get; set; }
    public required string Score { get; set; }
    public          int    SetId { get; set; }
    public          Set    Set   { get; set; } = null!;
}