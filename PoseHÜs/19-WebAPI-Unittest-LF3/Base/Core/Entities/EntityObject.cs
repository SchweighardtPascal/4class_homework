namespace Base.Core.Entities;

using System.ComponentModel.DataAnnotations;

using Base.Core.Contracts;

public class EntityObject : IEntityObject
{
    [Timestamp]
    public byte[]? RowVersion { get; set; }

    [Key]
    public int Id { get; set; }
}