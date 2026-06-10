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

public static class Task3
{
    public static IEnumerable<PopeCentury> Task3_GetCenturies(this IEnumerable<Pope> popes)
    {
        return popes.GroupBy(p => p.From / 100, (c, p) => new PopeCentury
        {
            From = c,
            To = c * 100 + 99,
            Popes = p.ToList()
        });
    }

    public static void Task3_Print(this IEnumerable<PopeCentury> popesByCentury)
    {
        Console.WriteLine("Task 3 : Group by century");
        Console.WriteLine(string.Join('\n',
            popesByCentury.Select(c =>
                $"====== {c.From}-{c.To} ====\n{c.Popes.ToOutputString()}")));
    }
}