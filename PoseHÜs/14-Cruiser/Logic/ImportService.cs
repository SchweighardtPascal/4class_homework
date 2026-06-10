namespace Logic;

using System.Linq;
using System.Threading.Tasks;

using Logic.Entities;
using Logic.ImportData;
using Logic.Tools.CsvImport;

public class ImportService(ApplicationDbContext dbContext) : IImportService
{
    public async Task ImportDbAsync()
    {
        var cruiserCsv = await new CsvImport<CruiserCsv>().ReadAsync("ImportData/Schiffe.txt");

        var companyLookup = cruiserCsv.Where(c => !string.IsNullOrWhiteSpace(c.Reederei))
            .Select(c => c.Reederei!)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Select(name => new ShippingCompany { Name = name })
            .ToDictionary(sc => sc.Name, sc => sc, StringComparer.OrdinalIgnoreCase);

        await dbContext.Companies.AddRangeAsync(companyLookup.Values);
        await dbContext.SaveChangesAsync();

        var shipsWithOldNames = cruiserCsv.Select(csv =>
        {
            var parts = (csv.Bemerkungen ?? string.Empty).Split(',')
                .Select(p => p.Trim())
                .ToList();

            var oldNames = parts.Where(p => p.StartsWith("ex ", StringComparison.OrdinalIgnoreCase))
                .Select(p => p[3..].Trim())
                .Where(p => !string.IsNullOrWhiteSpace(p))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            var cleanedRemark = string.Join(", ", parts.Where(p => !p.StartsWith("ex ", StringComparison.OrdinalIgnoreCase))
                .Where(p => !string.IsNullOrWhiteSpace(p)));

            companyLookup.TryGetValue(csv.Reederei ?? string.Empty, out var company);

            var ship = new CruiseShip
            {
                Name               = csv.Name,
                YearOfConstruction = new DateTime(csv.BJ, 1, 1),
                Tonnage            = csv.BRZ.HasValue ? (int)csv.BRZ.Value : null,
                Length             = csv.Laenge,
                Cabins             = csv.Kab.HasValue ? (int)csv.Kab.Value : null,
                Passengers         = csv.Pass.HasValue ? (int)csv.Pass.Value : null,
                Crew               = csv.Bes.HasValue ? (int)csv.Bes.Value : null,
                Remark             = string.IsNullOrWhiteSpace(cleanedRemark) ? null : cleanedRemark,
                ShippingCompanyId  = company?.Id,
            };

            return (ship, oldNames);
        }).ToList();

        await dbContext.Ships.AddRangeAsync(shipsWithOldNames.Select(x => x.ship));
        await dbContext.SaveChangesAsync();

        var shipNames = shipsWithOldNames.SelectMany(x => x.oldNames.Select(name => new ShipName
        {
            CruiseShipId = x.ship.Id,
            CruiseShip   = x.ship,
            Name         = name,
        })).ToList();

        if (shipNames.Count > 0)
        {
            await dbContext.AddRangeAsync(shipNames);
            await dbContext.SaveChangesAsync();
        }
    }
}