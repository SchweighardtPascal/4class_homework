namespace Logic.Entities;

public class CruiseShip : EntityObject
{
    public int? Cabins { get; init; }
    
    public int? Crew { get; init; }
    
    public decimal? Length { get; init; }
    
    public required string Name { get; init; }
    
    public int? Passengers { get; init; }
    
    public string? Remark  { get; init; }
    
    public ShippingCompany? ShippingCompany { get; init; }
    
    public int? ShippingCompanyId { get; init; }
    
    public int? Tonnage { get; init; }
    
    public DateTime YearOfConstruction { get; init; }
}