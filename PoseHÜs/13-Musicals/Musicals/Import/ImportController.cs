namespace Musicals.Import;

using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Musicals.Db;
using Musicals.Import.CsvEntities;
using Musicals.Tools;

public static class ImportController
{
    public static async Task<int> ImportMusicalsAsync(string fileName)
    {
        await using var dbContext = new MusicalsDbContext();

        var musicalsCsv = await new CsvImport<Musical>
        {
            DateFormat = "MMMM d, yyyy",
            TimeFormat = string.Empty,
            Encoding = Encoding.Unicode
        }
        .ReadAsync(fileName);

        await using var transaction = await dbContext.Database.BeginTransactionAsync();

        try
        {
            var musicalsDict = await dbContext.Musicals
                .Include(m => m.Characters)
                .Include(m => m.MusicalAuthors)
                    .ThenInclude(ma => ma.Author)
                .Include(m => m.MusicalAuthors)
                    .ThenInclude(ma => ma.AuthorType)
                .ToDictionaryAsync(m => m.Name);

            var authorsDict = await dbContext.Authors
                .ToDictionaryAsync(a => a.Name);

            var authorTypesDict = await dbContext.MusicalAuthorTypes
                .ToDictionaryAsync(t => t.Name);

            foreach (var csvMusical in musicalsCsv)
            {
                if (!musicalsDict.TryGetValue(csvMusical.Name, out var musical))
                {
                    musical = new Musicals.Entities.Musical
                    {
                        Name = csvMusical.Name,
                        Year = csvMusical.Year,
                        Content = csvMusical.Content
                    };

                    dbContext.Musicals.Add(musical);
                    musicalsDict.Add(musical.Name, musical);
                }
                else
                {
                    if (csvMusical.Year.HasValue)
                        musical.Year = csvMusical.Year;

                    if (!string.IsNullOrWhiteSpace(csvMusical.Content))
                        musical.Content = csvMusical.Content;
                }
                
                if (!string.IsNullOrWhiteSpace(csvMusical.Characters))
                {
                    var characterNames = csvMusical.Characters
                        .Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);

                    foreach (var name in characterNames)
                    {
                        if (musical.Characters.All(c => c.Name != name))
                        {
                            musical.Characters.Add(new Entities.Character
                            {
                                Name = name,
                                Musical = musical
                            });
                        }
                    }
                }
                
                var authorFields = new[]
                {
                    csvMusical.Author1,
                    csvMusical.Author2,
                    csvMusical.Author3
                };

                foreach (var field in authorFields)
                {
                    if (string.IsNullOrWhiteSpace(field))
                        continue;

                    var parts = field.Split(':', 2);
                    if (parts.Length != 2)
                        continue;

                    var typeName = parts[0].Trim();

                    if (!authorTypesDict.TryGetValue(typeName, out var authorType))
                    {
                        authorType = new Entities.MusicalAuthorType
                        {
                            Name = typeName
                        };

                        dbContext.MusicalAuthorTypes.Add(authorType);
                        authorTypesDict.Add(typeName, authorType);
                    }

                    var authorNames = parts[1]
                        .Split(" and ", StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);

                    foreach (var authorName in authorNames)
                    {
                        if (!authorsDict.TryGetValue(authorName, out var author))
                        {
                            author = new Musicals.Entities.Author
                            {
                                Name = authorName
                            };

                            dbContext.Authors.Add(author);
                            authorsDict.Add(authorName, author);
                        }

                        if (!musical.MusicalAuthors.Any(ma =>
                                ma.Author == author &&
                                ma.AuthorType == authorType))
                        {
                            musical.MusicalAuthors.Add(new Entities.MusicalAuthor
                            {
                                Musical = musical,
                                Author = author,
                                AuthorType = authorType
                            });
                        }
                    }
                }
            }

            var result = await dbContext.SaveChangesAsync();
            await transaction.CommitAsync();

            return result;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public static async Task<int> ImportAuthorsAsync(string fileName)
    {
        await using var dbContext = new MusicalsDbContext();

        var authorsCsv = await new CsvImport<Author>
        {
            DateFormat = "MMMM d, yyyy",
            TimeFormat = string.Empty,
            Encoding = Encoding.Unicode
        }
        .ReadAsync(fileName);

        await using var transaction = await dbContext.Database.BeginTransactionAsync();

        try
        {
            var authorsDict = await dbContext.Authors
                .ToDictionaryAsync(a => a.Name);

            foreach (var csvAuthor in authorsCsv)
            {
                if (!authorsDict.TryGetValue(csvAuthor.Name, out var author))
                {
                    author = new Musicals.Entities.Author
                    {
                        Name = csvAuthor.Name,
                        Born = csvAuthor.Born,
                        DateOfBirth = csvAuthor.DateOfBirth?.ToString("yyyy-MM-dd")
                    };

                    dbContext.Authors.Add(author);
                    authorsDict.Add(author.Name, author);
                }
                else
                {
                    if (!string.IsNullOrWhiteSpace(csvAuthor.Born))
                        author.Born = csvAuthor.Born;

                    if (csvAuthor.DateOfBirth.HasValue)
                        author.DateOfBirth = csvAuthor.DateOfBirth.Value.ToString("yyyy-MM-dd");
                }
            }

            var result = await dbContext.SaveChangesAsync();

            await transaction.CommitAsync();

            return result;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}