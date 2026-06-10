/*--------------------------------------------------------------
 *				HTBLA-Leonding / Class: 4xHIF
 *--------------------------------------------------------------
 *              Musterlösung-HA
 *--------------------------------------------------------------
 * Description: Popes
 *--------------------------------------------------------------
 */

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace Popes;

public static partial class PopeExtensions
{
    private static readonly char[] RomanLiterals = ['I', 'V', 'X'];

    [GeneratedRegex(@"^(?:(?<prefix>St\.|Blessed)\s+)?(?<name>[A-Za-z\s]+)(?<rest>.+)$")]
    private static partial Regex PopeRegex();

    [GeneratedRegex(@"^c\. AD\s*(?<from>\d+)(?:\s*-\s*(?<to>\d+))?")]
    private static partial Regex DateRegex();

    [GeneratedRegex(@"^(?<century>\d+)\. Jahrhundert: (?:\d+) bis (?:\d+) n\. Chr\.: (?<info>.+)$")]
    private static partial Regex CenturyRegex();

    public static Pope Parse(this string str)
    {
        var match = PopeRegex().Match(str);

        if (!match.Success) throw new FormatException($"Could not parse Pope from: '{str}'");

        var prefix = match.Groups["prefix"].Value;

        var (name, nameCount) = ParseName(match.Groups["name"].Value);

        var restParts = match.Groups["rest"].Value
            .Split('(', StringSplitOptions.RemoveEmptyEntries)
            .Select(p => p.Trim().TrimEnd(')'))
            .ToArray();

        var additionalName = restParts.Length > 1 ? restParts[^2] : string.Empty;
        var (from, to) = ParseDate(restParts[^1]);

        return new Pope
        {
            From = from,
            To = to,
            IsHoly = prefix == "St.",
            IsBlessed = prefix == "Blessed",
            Name = name,
            NameCount = nameCount,
            AdditionalName = additionalName
        };
    }

    public static PopeCenturyInfo ParseCentury(this string str, IEnumerable<Pope> popes)
    {
        var match = CenturyRegex().Match(str.Trim());

        if (!match.Success) throw new FormatException($"Could not parse Century from: '{str}'");

        var century = int.Parse(match.Groups["century"].Value);
        var from = (century - 1) * 100;
        var to = century * 100 - 1;
        var info = match.Groups["info"].Value;

        return new PopeCenturyInfo
        {
            From = from,
            To = to,
            Info = info,
            PopeNames = popes
                .Where(x => x.From <= to && x.From >= from)
                .OrderBy(x => x.From)
                .Select(x => x.Name)
                .ToList()
        };
    }

    public static string ToOutputString(this IEnumerable<Pope> popes)
    {
        return string.Join('\n', popes.Select(p => p.ToOutputString()));
    }

    private static string ToOutputString(this Pope pope)
    {
        var dateRange = pope.To.HasValue ? $"{pope.From}-{pope.To}" : $"{pope.From}-";
        var additional = string.IsNullOrEmpty(pope.AdditionalName)
            ? string.Empty
            : $"  ({pope.AdditionalName})";

        return $"{pope.Name,-19}{pope.NameCount,-7}{dateRange}{additional}";
    }

    private static (int from, int? to) ParseDate(string dateString)
    {
        var match = DateRegex().Match(dateString);

        if (!match.Success) throw new FormatException($"Could not parse date from: '{dateString}'");

        return (
            int.Parse(match.Groups["from"].Value),
            match.Groups["to"].Success ? int.Parse(match.Groups["to"].Value) : null
        );
    }

    private static (string name, string nameCount) ParseName(string nameStr)
    {
        var lookup = nameStr.Trim()
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .ToLookup(p => p.All(RomanLiterals.Contains));

        return (string.Join(" ", lookup[false]), string.Concat(lookup[true]));
    }
}