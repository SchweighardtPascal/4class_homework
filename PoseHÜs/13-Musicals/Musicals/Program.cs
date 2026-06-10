/*--------------------------------------------------------------
 *				HTBLA-Leonding / Class: 4xHIF
 *--------------------------------------------------------------
 *              Musterlösung-HA
 *--------------------------------------------------------------
 * Description: Musicals
 *--------------------------------------------------------------
 */

using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;

using Musicals.Db;
using Musicals.Import;

Console.WriteLine("Musicals");
Console.WriteLine("=====================");

await using (var dbContext = new MusicalsDbContext())
{
    Console.WriteLine("Delete Database");
    await dbContext.Database.EnsureDeletedAsync();
//    Console.WriteLine("Create Database");
//    await dbContext.Database.EnsureCreatedAsync();
    Console.WriteLine("Migrate Database");
    await dbContext.Database.MigrateAsync();
}


#region Import

Console.WriteLine("=====================");
Console.WriteLine("Import musicals");
int countTotal = 0;

foreach (var fullFileName in Directory.GetFiles("Import", "Musical*.csv"))
{
    var stopwatch = new Stopwatch();
    stopwatch.Start();

    var count = await ImportController.ImportMusicalsAsync(fullFileName);
    countTotal += count;

    stopwatch.Stop();

    Console.WriteLine($"Imported {fullFileName} / {count} in {stopwatch.Elapsed}");
}

Console.WriteLine($"Import done: {countTotal}");

Console.WriteLine("=====================");
Console.WriteLine("Import authors");
countTotal = 0;


foreach (var fullFileName in Directory.GetFiles("Import", "Authors*.csv"))
{
    var stopwatch = new Stopwatch();
    stopwatch.Start();

    var count = await ImportController.ImportAuthorsAsync(fullFileName);
    countTotal += count;

    stopwatch.Stop();

    Console.WriteLine($"Imported {fullFileName} / {count} in {stopwatch.Elapsed}");
}

Console.WriteLine($"Import done: {countTotal}");

#endregion

#region Queries

Console.WriteLine("=====================");

Console.WriteLine("All musicals:");

await PrintAsync();
return;

static void PrintWrapped(string prefix, string text, int maxWidth)
{
    if (string.IsNullOrWhiteSpace(text))
    {
        Console.WriteLine($"{prefix}");
        return;
    }

    var words       = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
    int prefixWidth = prefix.Length + 1;
    int lineWidth   = prefixWidth;

    Console.Write($"{prefix} ");

    foreach (var word in words)
    {
        if (lineWidth + word.Length > maxWidth)
        {
            Console.WriteLine();
            Console.Write(new string(' ', prefixWidth));
            lineWidth = prefixWidth;
        }

        Console.Write(word);
        lineWidth += word.Length;

        if (lineWidth >= maxWidth)
        {
            continue;
        }
        Console.Write(" ");
        lineWidth++;
    }

    Console.WriteLine();
}

static async Task PrintAsync()
{
    await using var db = new MusicalsDbContext();

    var musicals = await db.Musicals
        .Include(m => m.Characters)
        .Include(m => m.MusicalAuthors)
        .ThenInclude(ma => ma.Author)
        .Include(m => m.MusicalAuthors)
        .ThenInclude(ma => ma.AuthorType)
        .OrderBy(m => m.Name)
        .ToListAsync();

    foreach (var musical in musicals)
    {
        Console.WriteLine(musical.Name);

        if (musical.Year.HasValue)
            Console.WriteLine($"Year: {musical.Year}");

        if (!string.IsNullOrWhiteSpace(musical.Content))
            PrintWrapped("Content:", musical.Content, 80);

        if (musical.Characters.Count == 0)
        {
            var chars = string.Join(", ", musical.Characters
                .OrderBy(c => c.Name)
                .Select(c => c.Name));
            Console.WriteLine($"Characters: {chars}");
        }

        foreach (var ma in musical.MusicalAuthors.OrderBy(ma => ma.AuthorType.Name).ThenBy(ma => ma.Author.Name))
        {
            Console.WriteLine($"{ma.AuthorType.Name}: {ma.Author.Name}");
        }

        Console.WriteLine();
    }
}

#endregion