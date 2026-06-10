namespace Musicals.Entities;

using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

[Index(nameof(Name), IsUnique = true)]
public class Musical : EntityObject
{
    [Required]
    [MaxLength(256)]
    public required string Name { get; init; }

    public int? Year { get; set; }

    [MaxLength(1000)]
    public required string? Content { set; get; }

    public ICollection<Character> Characters { get; init; }
        = new List<Character>();

    public ICollection<MusicalAuthor> MusicalAuthors { get; init; }
        = new List<MusicalAuthor>();
}