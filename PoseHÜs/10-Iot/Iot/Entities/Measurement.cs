namespace Iot.Entities;

using System;

public class Measurement
{
    public int      Id    { get; set; }
    public DateTime Time  { get; set; }
    public double   Value { get; set; }

    public int   ActorId { get; set; }
    public Actor Actor   { get; set; } = null!;

    public int             MeasurementTypeId { get; set; }
    public MeasurementType MeasurementType   { get; set; } = null!;
}
