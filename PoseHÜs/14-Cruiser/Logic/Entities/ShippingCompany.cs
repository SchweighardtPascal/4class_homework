namespace Logic.Entities;

public class ShippingCompany : EntityObject
{
    public          string?          City        { get; init; }
    public          List<CruiseShip> CruiseShips { get; init; } = [];
    public required string            Name        { get; init; }
    public          string?           Plz         { get; init; }
    public          string?           Street      { get; init; }
    public          string?           StreetNo    { get; init; }
}