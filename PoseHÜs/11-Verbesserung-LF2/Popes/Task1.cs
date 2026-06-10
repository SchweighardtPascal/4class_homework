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

namespace Popes;

public static class Task1
{
    /// <summary>
    ///     Read the Csv File and return the result as an array.
    /// </summary>
    /// <param name="fileName"></param>
    /// <returns>All popes stored in the Csv file.</returns>
    public static IEnumerable<Pope> ReadPopesFromFile(string fileName)
    {
        return File.ReadAllLines(fileName)
            .Select(line => line.Parse());
    }

    public static void Task1_Print(this IEnumerable<Pope> popes)
    {
        Console.WriteLine("Task 1 : All popes");
        Console.Write(popes.ToOutputString());
    }
}