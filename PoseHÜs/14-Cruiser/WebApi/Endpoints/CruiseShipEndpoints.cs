namespace WebApi.Endpoints;

using Logic;
using Logic.Entities;

using Microsoft.EntityFrameworkCore;

public static class CruiseShipEndpoints
{
    public static void MapCruiseShipEndpoints(this IEndpointRouteBuilder app, string baseRoute)
    {
        var ships = app.MapGroup($"{baseRoute}").WithTags("CruiseShips");

        // GET: api/CruiseShips
        ships.MapGet("", async (ApplicationDbContext dbContext)
            => await dbContext.Ships.AsNoTracking().Include(s => s.ShippingCompany)
                .Select(s => new
                {
                    s.Id,
                    s.Name,
                    s.YearOfConstruction,
                    s.Tonnage,
                    s.Length,
                    s.Cabins,
                    s.Passengers,
                    s.Crew,
                    s.Remark,
                    ShippingCompany = s.ShippingCompany == null ? null : new
                    {
                        s.ShippingCompany.Id,
                        s.ShippingCompany.Name,
                    }
                }).ToListAsync()
        ).WithName("GetCruiseShips").Produces<List<CruiseShip>>();
    }
}