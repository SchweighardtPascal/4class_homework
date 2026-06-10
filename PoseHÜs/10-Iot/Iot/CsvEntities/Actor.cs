namespace Iot.CsvEntities;

using System;

public class Actor
{
    public int      Id          { get; set; }
    public string   Name        { get; set; }
    public DateTime FirstSeen   { get; set; }
    public int      ActorTypeId { get; set; }
}