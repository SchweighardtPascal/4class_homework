namespace Musicals.Entities;

using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

[Index(nameof(Name), IsUnique = true)]
public class MusicalAuthorType : EntityObject
{
    [Required]
    [MaxLength(256)]
    public required string Name { get; init; }

    public ICollection<MusicalAuthor> MusicalAuthors { get; init; }
        = new List<MusicalAuthor>();
}