namespace Core.Entities;

using Base.Core.Entities;

public class Rating : EntityObject
{
    public required int    Rate   { get; set; }
    public          string Remark { get; set; } = "";
    public int StatementId { get; set; }
    public Statement Statement { get; set; } = null!;
    public required string UserName  { get; set; }
}