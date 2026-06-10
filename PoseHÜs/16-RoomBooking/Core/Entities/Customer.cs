namespace Core.Entities;

using System.Collections.Generic;

using Base.Core.Entities;

public class Customer : EntityObject
{
    public required string FirstName { get; set; }
    public required string LastName  { get; set; }
    public required string CreditCardNumber     { get; set; }
    public required string Email     { get; set; }
    public List<Booking> Bookings { get; set; } = [];
}