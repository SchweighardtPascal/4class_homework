/*--------------------------------------------------------------
*				HTBLA-Leonding / Class: 1xHIF
*--------------------------------------------------------------
*              Musterlösung-HA
*--------------------------------------------------------------
* Description: SpaceShuttle
*--------------------------------------------------------------
*/

namespace SpaceShuttle;

using System;

public class SpaceShuttleStart
{
    public required long     No          { get; init; }
    public required DateTime LaunchDate  { get; init; }
    public required string   Mission     { get; init; }
    public required string   Shuttle     { get; init; }
    public required string   LaunchPad   { get; init; }
    public required string   LandingSite { get; init; }
    public required string   Notes       { get; init; }
}