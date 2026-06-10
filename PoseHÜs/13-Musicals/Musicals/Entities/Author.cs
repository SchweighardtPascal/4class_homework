namespace Musicals.Entities;

using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

[Index(nameof(Name), IsUnique = true)]
public class Author : EntityObject
{
    [Required]
    [MaxLength(256)]
    public required string Name { get; init; }

    [MaxLength(256)]
    public string? DateOfBirth { get; set; }

    [MaxLength(256)]
    public string? Born { get; set; }

    public ICollection<MusicalAuthor> MusicalAuthors { get; init; } = new List<MusicalAuthor>();
}