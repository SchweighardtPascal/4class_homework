namespace Base.Core.Entities;

using Base.Core.Contracts;

public class EntityObject : IEntityObject
{
    public byte[]? RowVersion { get; set; }
    public int     Id         { get; set; }
}