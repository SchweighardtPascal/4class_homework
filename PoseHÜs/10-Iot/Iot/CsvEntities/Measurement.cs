namespace Iot.CsvEntities;

using System;

public class Measurement
{
    public int      Id                { get; set; }
    public double   Value             { get; set; }
    public DateTime Time              { get; set; }
    public int      ActorId           { get; set; }
    public int      MeasurementTypeId { get; set; }
}