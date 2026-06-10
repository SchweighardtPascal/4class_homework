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
using System.IO;
using System.Linq;
using System.Text;

namespace Popes;

public static class Task4
{
    public static IEnumerable<PopeCenturyInfo> Task4_GetCenturies(this IEnumerable<Pope> popes)
    {
        var centuries = File.ReadAllLines("Data/Centuries.txt", Encoding.UTF8);
        return centuries.Select(c => c.ParseCentury(popes));
    }

    public static void Task4_Print(this IEnumerable<PopeCenturyInfo> popesByCentury)
    {
        Console.WriteLine("=====================");
        Console.WriteLine("Task 4 : Group by century");

        Console.WriteLine(string.Join('\n',
            popesByCentury
                .Select(c => $"{c.From}-{c.To}\n\t({string.Join(", ", c.PopeNames)})\n\t{c.Info}")));
    }
}