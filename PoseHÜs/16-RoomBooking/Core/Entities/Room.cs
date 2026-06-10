namespace Core.Entities;

using System.Collections.Generic;

using Base.Core.Entities;

public class Room : EntityObject
{
    public required string        RoomNumber { get; set; }
    public required RoomType      RoomType   { get; set; }
    public          List<Booking> Bookings   { get; set; } = [];
}