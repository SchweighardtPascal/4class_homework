/*--------------------------------------------------------------
 *				HTBLA-Leonding / Class: 1xHIF
 *--------------------------------------------------------------
 *              Musterlösung-HA
 *--------------------------------------------------------------
 * Description: Iot
 *--------------------------------------------------------------
 */

using System;
using System.Linq;
using System.Text;

using Iot.CsvEntities;
using Iot.Tools;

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

#region Convert to Entities (with navigation properties)

var actorTypes = actorsTypeCsv.GroupJoin(actorsCsv, type => type.Id, actor => actor.ActorTypeId, (type, actorGroup) =>
{
    var actorType = new Iot.Entities.ActorType
    {
        Id   = type.Id,
        Name = type.Name
    };

    var actors = actorGroup.Select(actor => new Iot.Entities.Actor
    {
        Id          = actor.Id,
        Name        = actor.Name,
        FirstSeen   = actor.FirstSeen,
        ActorTypeId = actor.ActorTypeId,
        ActorType   = actorType
    });

    actorType.Actors.AddRange(actors);
    return actorType;
}).ToList();

var actors = actorTypes.SelectMany(type => type.Actors).ToList();

var measurementTypes = measurementTypesCsv.GroupJoin(measurementsCsv, type => type.Id, measurement => measurement.MeasurementTypeId, (type, measurementGroup) =>
{
    var measurementType = new Iot.Entities.MeasurementType
    {
        Id      = type.Id,
        Name    = type.Name,
        Comment = type.Comment
    };

    var measurements = actors.GroupJoin(measurementGroup, actor => actor.Id, measurement => measurement.ActorId, (actor, measurementActorGroup) =>
    {
        var actorMeasurements = measurementActorGroup.Select(measurement => new Iot.Entities.Measurement
        {
            Id                = measurement.Id,
            Time              = measurement.Time,
            Value             = measurement.Value,
            ActorId           = measurement.ActorId,
            Actor             = actor,
            MeasurementTypeId = measurement.MeasurementTypeId,
            MeasurementType   = measurementType
        }).ToList();

        actor.Measurements.AddRange(actorMeasurements);
        return actorMeasurements;
    }).SelectMany(x => x);

    measurementType.Measurements.AddRange(measurements);
    return measurementType;
}).ToList();

var measurements = measurementTypes.SelectMany(type => type.Measurements).ToList();

#endregion

#region some Reports

Console.WriteLine("List of Actors");
Console.WriteLine("Id Name              Count");
Console.WriteLine("==========================");

var report1 = actors.Select(actor => new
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

var report2 = measurementTypes.Select(type => new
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

var report3 = actors.SelectMany(actor => actor.Measurements, (actor, measurement) => new
    {
        ActorName       = actor.Name,
        MeasurementType = measurement.MeasurementType.Name,
        measurement.Value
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
    .OrderBy(r => r.ActorName)
    .ThenBy(r => r.MeasurementType);

Console.WriteLine(string.Join('\n', report3.Select(r
    => $"{r.ActorName,-15} {r.MeasurementType,-18} {r.Count,5} {r.Min,11} {r.Max,10}")));

#endregion