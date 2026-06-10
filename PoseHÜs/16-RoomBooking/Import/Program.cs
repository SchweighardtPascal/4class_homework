using Base.Tools.CsvImport;

using Core.Entities;

using Import.ImportData;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

using Persistence;

using System;
using System.Linq;

using Core.Contracts;

using Room = Import.ImportData.Room;

var builder = Host.CreateApplicationBuilder(args);


var configuration = builder.Configuration;

var connectionString = configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services
    .AddDbContext<ApplicationDbContext>(options =>
        options.UseSqlServer(connectionString))
    .AddScoped<IUnitOfWork, UnitOfWork>()
    ;

var host = builder.Build();

Console.WriteLine("Migrate Database");

using (var scope = host.Services.CreateScope())
{
    var uow = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
    await uow.DeleteDatabaseAsync();
    await uow.MigrateDatabaseAsync();
}

Console.WriteLine("Import Data");

using (var scope = host.Services.CreateScope())
{
    var uow         = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
    var bookingsCsv = await new CsvImport<Bookings>().ReadAsync("ImportData/Bookings.csv");
    var roomsCsv = await new CsvImport<Room>().ReadAsync("ImportData/Rooms.csv");
    
    var customerDict = (await uow.Customers.GetAsync())
        .ToDictionary(c => c.Email);
    
    var roomDict = (await uow.Rooms.GetAsync())
        .ToDictionary(r => r.RoomNumber);
    
    var roomsCsvDict = roomsCsv.ToDictionary(r => r.RoomNumber);

    foreach (var bookingCsv in bookingsCsv)
    {
        if (!customerDict.TryGetValue(bookingCsv.EmailAddress, out var customer))
        {
            customer = new Customer
            {
                FirstName        = bookingCsv.FirstName,
                LastName         = bookingCsv.LastName,
                CreditCardNumber = bookingCsv.CreditCardNumber,
                Email            = bookingCsv.EmailAddress
            };
            
            await uow.Customers.AddAsync(customer);
            
            customerDict.Add(customer.Email, customer);
        }
        
        if(!roomDict.TryGetValue(bookingCsv.RoomNumber, out var room))
        {
            var roomCsv = roomsCsvDict[bookingCsv.RoomNumber];
            room = new Core.Entities.Room
            {
                RoomNumber = bookingCsv.RoomNumber,
                RoomType = (RoomType)roomCsv.RoomType
            };
            
            await uow.Rooms.AddAsync(room);
            
            roomDict.Add(room.RoomNumber, room);
        }
        
        var booking = new Booking
        {
            From = bookingCsv.From,
            To = bookingCsv.To,
            Customer = customer,
            Room = room
        };
        
        await uow.Bookings.AddAsync(booking);
    }
    await uow.SaveChangesAsync();
}

Console.WriteLine("done");