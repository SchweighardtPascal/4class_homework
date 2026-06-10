/*--------------------------------------------------------------
*				HTBLA-Leonding / Class: 1xHIF
*--------------------------------------------------------------
*              Musterlösung-HA
*--------------------------------------------------------------
* Description: Fussballmeisterschaft
*--------------------------------------------------------------
*/

namespace FussballMeisterschaft;

public static class GameExtensions
{
    public static int GetPoint(this Game game, string forTeam)
    {
        if (game.Score.GuestScore == game.Score.HomeScore)
        {
            return 1;
        }
        
        if (forTeam == game.HomeTeam)
        {
            return game.Score.HomeScore - game.Score.GuestScore > 0 ? 2 : 0;
        }
        return game.Score.GuestScore - game.Score.HomeScore > 0 ? 2 : 0;
    }
}