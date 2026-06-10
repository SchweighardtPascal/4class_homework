/*--------------------------------------------------------------
*				HTBLA-Leonding / Class: 1xHIF
*--------------------------------------------------------------
*              Musterlösung-HA
*--------------------------------------------------------------
* Description: Fussballmeisterschaft
*--------------------------------------------------------------
*/

namespace FussballMeisterschaft;

using System.Collections.Generic;
using System.Linq;

public static class GameListExtensions
{
    public static IEnumerable<string> GetTeams(this IEnumerable<Game> games)
    {
        return games.SelectMany(g => new[] { g.HomeTeam, g.GuestTeam }).Distinct().Order();
    }
    
    public static IEnumerable<string> GetHomeTeams(this IEnumerable<Game> games)
    {
        return games.Select(g => g.HomeTeam).Distinct().Order();
    }

    public static IEnumerable<string> GetGuestTeams(this IEnumerable<Game> games)
    {
        return games.Select(g => g.GuestTeam).Distinct().Order();
    }

    public static IEnumerable<Game> FilterGamesByHomeTeam(this IEnumerable<Game> games, string team)
    {
        return games.Where(g => g.HomeTeam == team);
    }

    public static IEnumerable<Game> FilterGamesByGuestTeam(this IEnumerable<Game> games, string team)
    {
        return games.Where(g => g.GuestTeam == team);
    }
}