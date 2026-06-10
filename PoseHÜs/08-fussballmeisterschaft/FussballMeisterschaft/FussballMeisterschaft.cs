/*--------------------------------------------------------------
*				HTBLA-Leonding / Class: 1xHIF
*--------------------------------------------------------------
*              Musterlösung-HA
*--------------------------------------------------------------
* Description: FussballMeisterschaft
*--------------------------------------------------------------
*/

using FussballMeisterschaft;
using FussballMeisterschaft.Tools;

Console.WriteLine("Fussball-Meisterschaft");
Console.WriteLine("=====================");

string fileName = "Games.csv";

if (args.Length >= 1)
{
    fileName = args[0];
}

IEnumerable<Game> ReadGamesFromFile(string fileName)
{
    var csvImporter = new CsvImport<GameCsv>
    {
        DateFormat = "d.M.yyyy",
        TimeFormat = "H:m"
    };

    return csvImporter.Read(fileName).Select(gameCsv =>
    {
        int[] score = gameCsv.Score.Split(':').Select(s => int.Parse(s.Trim(')').Trim('('))).ToArray();
        return new Game
        {
            Round     = gameCsv.Round,
            Date      = gameCsv.Date,
            HomeTeam  = gameCsv.HomeTeam,
            GuestTeam = gameCsv.GuestTeam,
            Score = (score[0], score[1])
        };
    });
}


var games = ReadGamesFromFile(fileName).ToList();

void PrintTeams(IEnumerable<string> teams)
{
    foreach (var team in teams)
    {
        Console.WriteLine(team);
    }
}

PrintTeams(games.GetTeams());

void PrintGames(IEnumerable<Game> games)
{
    foreach (var game in games)
    {
        Console.WriteLine($"{game.Round} {game.Date} {game.HomeTeam} vs {game.GuestTeam} ({game.Score.HomeScore}:{game.Score.GuestScore})");
    }
}


foreach (var team in games.GetHomeTeams())
{
    Console.WriteLine();
    Console.WriteLine($"All Games of Home Team: {team}");
    PrintGames(games.FilterGamesByHomeTeam(team));
}

foreach (var team in games.GetGuestTeams())
{
    Console.WriteLine();
    Console.WriteLine($"All Games of Guest Team: {team}");

    PrintGames(games.FilterGamesByGuestTeam(team));
}

foreach (var team in games.GetTeams())
{
    Console.WriteLine();
    Console.WriteLine($"All Games of Team: {team}");

    PrintGames(games);
}

Console.WriteLine();
Console.WriteLine("Goals statistics (goals)");

foreach (var team in games.GetTeams())
{
    var goalsHome = games.FilterGamesByHomeTeam(team).Sum(g => g.Score.HomeScore);
    var goalsGuest = games.FilterGamesByGuestTeam(team).Sum(g => g.Score.GuestScore);
    Console.WriteLine($"{team,-40} {goalsGuest + goalsHome} {goalsHome} {goalsGuest}");
}

Console.WriteLine();
Console.WriteLine("Goals statistics (got-goals)");

foreach (var team in games.GetTeams())
{
    var goalsHome  = games.FilterGamesByHomeTeam(team).Sum(g => g.Score.GuestScore);
    var goalsGuest = games.FilterGamesByGuestTeam(team).Sum(g => g.Score.HomeScore);
    Console.WriteLine($"{team,-40} {goalsGuest + goalsHome} {goalsHome} {goalsGuest}");
}

Console.WriteLine();
Console.WriteLine("Points");

foreach (var team in games.GetTeams())
{
    var pointsHome  = games.FilterGamesByHomeTeam(team).Sum(g => g.GetPoint(team));
    var pointsGuest = games.FilterGamesByGuestTeam(team).Sum(g => g.GetPoint(team));
    Console.WriteLine($"{team,-40} {pointsHome+pointsGuest} {pointsHome} {pointsGuest}");
}