namespace Iot.Entities;

using System;
using System.Collections.Generic;

public class Actor
{
    public          int      Id        { get; set; }
    public required string   Name      { get; set; }
    public          DateTime FirstSeen { get; set; }

    public int       ActorTypeId { get; set; }
    public ActorType ActorType   { get; set; } = null!;

    public List<Measurement> Measurements { get; set; } = [];
}