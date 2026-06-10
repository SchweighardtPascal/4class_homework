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
using Popes;

Console.WriteLine("Popes from ChatGPT");
Console.WriteLine("=====================");

var allPopes = Task1();
Task2(allPopes);
Task3(allPopes);
Task4(allPopes);

IList<Pope> Task1()
{
    var fileName = "Data/PopeListFromChatGPT.txt";

    var popes = Popes.Task1.ReadPopesFromFile(fileName).ToList();
    popes.Task1_Print();

    return popes;
}

void Task2(IEnumerable<Pope> popes)
{
    var names = popes.Task2_GetNames();
    names.Task2_Print();
}

void Task3(IEnumerable<Pope> popes)
{
    var popeCenturies = popes.Task3_GetCenturies();
    popeCenturies.Task3_Print();
}

void Task4(IEnumerable<Pope> popes)
{
    var centuries = popes.Task4_GetCenturies();
    centuries.Task4_Print();
}