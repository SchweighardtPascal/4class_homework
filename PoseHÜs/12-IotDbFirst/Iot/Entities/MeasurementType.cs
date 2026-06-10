namespace Iot.Entities;

using System.Collections.Generic;

public class MeasurementType
{
    public          int    Id      { get; set; }
    public required string Name    { get; set; }
    public          string Comment { get; set; } = string.Empty;

    public List<Measurement> Measurements { get; set; } = [];
}