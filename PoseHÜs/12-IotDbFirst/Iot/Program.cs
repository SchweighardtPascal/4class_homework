/*--------------------------------------------------------------
 *				HTBLA-Leonding / Class: 1xHIF
 *--------------------------------------------------------------
 *              Musterlösung-HA
 *--------------------------------------------------------------
 * Description: Iot
 *--------------------------------------------------------------
 */

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using Iot.CsvEntities;
using Iot.Db;
using Iot.Tools;

using Microsoft.EntityFrameworkCore;

Console.WriteLine("Iot");
Console.WriteLine("=====================");

#region Import Csvs

var fileNameActor           = "Actor.csv";
var fileNameActorType       = "ActorType.csv";
var fileNameMeasurement     = "Measurement.csv";
var fileNameMeasurementType = "MeasurementType.csv";

var actorsCsv = new CsvImport<Actor>
{
    DateFormat = "yyyy/MM/dd",
    TimeFormat = "HH:mm:ss",
    Encoding   = Encoding.UTF8
}.Read(fileNameActor);

var actorsTypeCsv = new CsvImport<ActorType>
{
    DateFormat = "yyyy/MM/dd",
    TimeFormat = "HH:mm:ss",
    Encoding   = Encoding.UTF8
}.Read(fileNameActorType);

var measurementsCsv = new CsvImport<Measurement>
{
    DateFormat = "yyyy/MM/dd",
    TimeFormat = "HH:mm:ss",
    Encoding   = Encoding.UTF8
}.Read(fileNameMeasurement);

var measurementTypesCsv = new CsvImport<MeasurementType>
{
    DateFormat = "yyyy/MM/dd",
    TimeFormat = "HH:mm:ss",
    Encoding   = Encoding.UTF8
}.Read(fileNameMeasurementType);

#endregion

#region Import to Db

var db = new IotDbContext();

var actorTypesCache       = actorsTypeCsv.ToDictionary(actorType => actorType.Id);
var measurementTypesCache = measurementTypesCsv.ToDictionary(measurementType => measurementType.Id);
var measurementsByActorCache = measurementsCsv
    .GroupBy(measurementType => measurementType.ActorId)
    .ToDictionary(group => group.Key, group => group.ToList());


var measurementTypeEntities = new Dictionary<int, Iot.Entities.MeasurementType>();
var actorTypeEntities       = new Dictionary<int, Iot.Entities.ActorType>();

var actors = actorsCsv.Select(actor =>
{
    if (!actorTypeEntities.TryGetValue(actor.ActorTypeId, out var actorType))
    {
        var actorTypeCsv = actorTypesCache[actor.ActorTypeId];

        actorType = new Iot.Entities.ActorType
        {
            Id   = actorTypeCsv.Id,
            Name = actorTypeCsv.Name
        };

        actorTypeEntities[actor.ActorTypeId] = actorType;
    }

    if (!measurementsByActorCache.TryGetValue(actor.Id, out var measurementsByActor)) measurementsByActor = [];

    var measurements = measurementsByActor.Select(measurement =>
    {
        if (!measurementTypeEntities.TryGetValue(measurement.MeasurementTypeId, out var measurementType))
        {
            var measurementTypeCsv = measurementTypesCache[measurement.MeasurementTypeId];

            measurementType = new Iot.Entities.MeasurementType
            {
                Id      = measurementTypeCsv.Id,
                Name    = measurementTypeCsv.Name,
                Comment = measurementTypeCsv.Comment
            };

            measurementTypeEntities[measurement.MeasurementTypeId] = measurementType;
        }

        return new Iot.Entities.Measurement
        {
            Id                = measurement.Id,
            Value             = measurement.Value,
            Time              = measurement.Time,
            MeasurementType   = measurementType,
            MeasurementTypeId = measurement.MeasurementTypeId
        };
    });

    return new Iot.Entities.Actor
    {
        Id           = actor.Id,
        Name         = actor.Name,
        FirstSeen    = actor.FirstSeen,
        ActorTypeId  = actor.ActorTypeId,
        ActorType    = actorType,
        Measurements = measurements.ToList()
    };
});

await db.Actor.AddRangeAsync(actors);
await db.SaveChangesAsync();

Console.WriteLine((await db.Measurement.ToListAsync()).Count);

#endregion

#region Query

Console.WriteLine("List of Actors");
Console.WriteLine("Id Name              Count");
Console.WriteLine("==========================");

Console.WriteLine("List of Actors");
Console.WriteLine("Id Name              Count");
Console.WriteLine("==========================");

var report1 = db.Actor.Select(actor => new
{
    actor.Id,
    actor.Name,
    actor.Measurements.Count
});

Console.WriteLine(string.Join('\n', report1.Select(r =>
    $"{r.Id,2} {r.Name,-17} {r.Count,5}")));

Console.WriteLine();
Console.WriteLine("List of Measurement-Types");
Console.WriteLine("Id Name              Count");
Console.WriteLine("==========================");

var report2 = db.MeasurementType.Select(type => new
{
    type.Id,
    type.Name,
    type.Measurements.Count
});

Console.WriteLine(string.Join('\n', report2.Select(r =>
    $"{r.Id,2} {r.Name,-17} {r.Count,5}")));

Console.WriteLine();
Console.WriteLine("List of Actor by Measurement-Types");
Console.WriteLine("Actor           Measurement        Count         Min        Max");
Console.WriteLine("===============================================================");

var report3 = db.Measurement
    .Select(m => new
    {
        ActorName       = m.Actor.Name,
        MeasurementType = m.MeasurementType.Name,
        m.Value
    })
    .GroupBy(x => new { x.ActorName, x.MeasurementType })
    .Select(g => new
    {
        g.Key.ActorName,
        g.Key.MeasurementType,
        Count = g.Count(),
        Min   = g.Min(x => x.Value),
        Max   = g.Max(x => x.Value)
    })
    .OrderBy(x => x.ActorName)
    .ThenBy(x => x.MeasurementType);

Console.WriteLine(string.Join('\n', report3.Select(r
    => $"{r.ActorName,-15} {r.MeasurementType,-18} {r.Count,5} {r.Min,11} {r.Max,10}")));

#endregion