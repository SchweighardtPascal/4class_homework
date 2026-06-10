/*--------------------------------------------------------------
*				HTBLA-Leonding / Class: 1xHIF
*--------------------------------------------------------------
*              Musterlösung-HA
*--------------------------------------------------------------
* Description: Fussballmeisterschaft
*--------------------------------------------------------------
*/

namespace FussballMeisterschaft;

using System;

public class Game
{
    public int      Round         { get; set; }
    public DateTime Date          { get; set; }
    public string   HomeTeam      { get; set; } = string.Empty;
    public string   GuestTeam     { get; set; } = string.Empty;
    public (int HomeScore, int GuestScore) Score { get; set; }
}