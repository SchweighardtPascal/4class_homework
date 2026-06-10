namespace Musicals.Entities;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Character : EntityObject
{
    [Required]
    [MaxLength(256)]
    public required string Name { get; init; }

    public int MusicalId { get; init; }

    [ForeignKey(nameof(MusicalId))]
    public required Musical Musical { get; init; }
}