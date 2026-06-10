namespace Logic.Entities;

public class ShipName : EntityObject
{
    public required int CruiseShipId  { get; init; }
    
    public required CruiseShip CruiseShip { get; init; } 
    
    public required string Name { get; init; }
}