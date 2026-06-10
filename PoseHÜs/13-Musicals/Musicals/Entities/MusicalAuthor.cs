namespace Musicals.Entities;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

[Index(nameof(MusicalId), nameof(AuthorId), nameof(MusicalAuthorTypeId), IsUnique = true)]
public class MusicalAuthor : EntityObject
{
    public int MusicalId { get; init; }

    [ForeignKey(nameof(MusicalId))]
    public required Musical Musical { get; init; }

    public int AuthorId { get; init; }

    [ForeignKey(nameof(AuthorId))]
    public required Author Author { get; init; }
    
    public int MusicalAuthorTypeId { get; init; }

    [ForeignKey(nameof(MusicalAuthorTypeId))]
    public required MusicalAuthorType AuthorType { get; init; }
}