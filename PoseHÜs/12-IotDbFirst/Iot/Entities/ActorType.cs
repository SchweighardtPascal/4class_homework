namespace Iot.Entities;

using System.Collections.Generic;

public class ActorType
{
    public          int         Id     { get; set; }
    public required string      Name   { get; set; }
    public          List<Actor> Actors { get; set; } = [];
}