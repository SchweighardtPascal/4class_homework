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

namespace Popes;

public static class Task2
{
    public static IEnumerable<PopeNames> Task2_GetNames(this IEnumerable<Pope> popes)
    {
        return popes.GroupBy(p => p.Name)
            .Select(g => new PopeNames
            {
                Name = g.Key,
                First = g.Min(p => p.From),
                Last = g.Max(p => p.To ?? p.From),
                Popes = g.ToList()
            })
            .OrderByDescending(pn => pn.Last - pn.First)
            .ThenBy(pn => pn.Name);
    }

    public static void Task2_Print(this IEnumerable<PopeNames> names)
    {
        Console.WriteLine("Task 2 : Group by name");
        Console.WriteLine(string.Join('\n',
            names.Select(n =>
                $"====== {n.Name}:{n.Popes.Count} {n.First}-{n.Last} ====\n{n.Popes.ToOutputString()}")));
    }
}