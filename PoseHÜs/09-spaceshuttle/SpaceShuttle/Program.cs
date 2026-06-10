/*--------------------------------------------------------------
*				HTBLA-Leonding / Class: 1xHIF
*--------------------------------------------------------------
*              Musterlösung-HA
*--------------------------------------------------------------
* Description: SpaceShuttle
*--------------------------------------------------------------
*/

using System;
using System.Linq;

using SpaceShuttle.Tools;

Console.WriteLine("Space-Shuttle");
Console.WriteLine("=====================");

string fileNameShuttle      = "SpaceShuttle.csv";
string fileNameShuttleName  = "SpaceShuttleName.csv";
string fileNameShuttleStart = "SpaceShuttleStart.csv";

var shuttles = new CsvImport<SpaceShuttle.SpaceShuttle>()
{
    DateFormat = "dd.MM.yyyy",
    TimeFormat = "H:m"
}.Read(fileNameShuttle);

var shuttleNames = new CsvImport<SpaceShuttle.SpaceShuttleName>().Read(fileNameShuttleName);

var shuttleStarts = new CsvImport<SpaceShuttle.SpaceShuttleStart>()
{
    DateFormat = "dd.MM.yyyy",
    TimeFormat = "H:m"
}.Read(fileNameShuttleStart);

#region Task1

var shuttleInfos = shuttleStarts.GroupBy(start => start.Shuttle)
    .Select(group => new
    {
        name = group.Key,
        launchCount = group.Count(),
        firstLaunchDate = group.First().LaunchDate,
        lastLaunchDate = group.Last().LaunchDate
    }).OrderBy(shuttleInfo => shuttleInfo.firstLaunchDate);

foreach (var shuttleInfo in shuttleInfos)
{
    Console.WriteLine($"The shuttle '{shuttleInfo.name}' was launched {shuttleInfo.launchCount} times, first at {shuttleInfo.firstLaunchDate} and last at {shuttleInfo.lastLaunchDate}");
}

#endregion

#region Task2

var launchPadInfos = shuttleStarts.GroupBy(start => (start.Shuttle, start.LaunchPad))
    .Select(g => new
    {
        launchPadAndShuttle = g.Key,
        missions = g.Select(mission => new
        {
            missionName = mission.Mission,
            datum = mission.LaunchDate
        }).OrderByDescending(mission => mission.datum)
    });

foreach (var launchPadInfo in launchPadInfos)
{
    var (shuttleName, launchPadName) = launchPadInfo.launchPadAndShuttle;
    Console.WriteLine($"Missions that used the shuttle '{shuttleName}' and the launch pad '{launchPadName}': \n");

    foreach (var mission in launchPadInfo.missions)
    {
        Console.WriteLine($"{mission.missionName}, {mission.datum}");
    }
    Console.WriteLine();
}

#endregion

#region Task3 - join

var shuttleNameInfos = shuttles
    .Join(shuttleNames,
        shuttle => shuttle.Name,
        name => name.ShuttleName,
        (shuttleInfo, nameInfo) => new
        {
            shuttleName = shuttleInfo.Name,
            shuttleInfo.OVNo,
            originOfName = (nameInfo.NameFrom, nameInfo.ShipLiveNameFrom)
        });

foreach (var shuttleNameInfo in shuttleNameInfos)
{
    Console.WriteLine($"The name of the shuttle '{shuttleNameInfo.shuttleName} with OVNo: {shuttleNameInfo.OVNo} originates from {shuttleNameInfo.originOfName}");
}

#endregion

#region Task4 - join-join

var shuttleStartsWithNameInfos = shuttleStarts.Join(shuttles, 
    start => start.Shuttle, 
    shuttle => shuttle.Name, 
    (start, shuttle) => new
    {
        shuttle,
        start
    }).Join(shuttleNames, 
    x => x.shuttle.Name, 
    name => name.ShuttleName,
    (x, name) => new
    {
        x.start.Mission,
        x.start.LaunchDate,
        name.NameFrom,
        x.shuttle.OVNo,
        x.shuttle.Name
    });

foreach (var s in shuttleStartsWithNameInfos)
{
    Console.WriteLine($"The shuttle with name {s.Name} ({s.NameFrom}) and OVNo: {s.OVNo} was launched on the {s.LaunchDate} in the mission {s.Mission}");
}

#endregion

#region Task5 - join-group

var shuttleStartsNamesYears = shuttleStarts.Join(
        shuttles,
        st => st.Shuttle,
        s => s.Name,
        (st, s) => new
        {
            st.LaunchDate,
            st.LaunchPad,
            st.Mission,
            st.Shuttle,
            s.OVNo,
            Jahr = st.LaunchDate.Year
        })
    .GroupBy(x => new { x.Shuttle, x.OVNo,  x.Jahr })
    .OrderBy(g => g.Key.Shuttle)
    .ThenBy(g => g.Key.Jahr);

foreach (var s in shuttleStartsNamesYears)
{
    Console.WriteLine($"The shuttle '{s.Key.Shuttle}' with OVNo: {s.Key.OVNo} took part in the following missions in year {s.Key.Jahr}.");
    foreach (var m in s)
    {
        Console.WriteLine($"Mission {m.Mission} at {m.LaunchDate} from the launchpad {m.LaunchPad}.");
    }
    Console.WriteLine();
}

#endregion
