namespace WebAPI.Endpoints;

using Core.Contracts;
using Core.Entities;

using WebAPI.Filters;

public record CustomerDto(
    int Id,
    string FirstName,
    string LastName,
    string Email,
    string CreditCardNumber
);

public record BookingDto(
    int Id,
    int CustomerId,
    int RoomId,
    DateTime CheckInDate,
    DateTime? CheckOutDate
);

public static class CustomerEndpoints
{
    #region Dto-Entity Mapping
    public static Customer ToEntity(CustomerDto dto)
    {
        return new Customer
        {
            Id = dto.Id,
            FirstName        = dto.FirstName,
            LastName         = dto.LastName,
            Email            = dto.Email,
            CreditCardNumber = dto.CreditCardNumber
        };
    }

    public static CustomerDto? ToDto(Customer? customer)
    {
        if(customer is null)
        {
            return null;
        }
        
        return new CustomerDto(
            customer.Id,
            customer.FirstName,
            customer.LastName,
            customer.Email,
            customer.CreditCardNumber
        );
    }
    
    public static IList<CustomerDto>? ToDto(IList<Customer>? list)
    {
        if (list is null)
        {
            return null;
        }

        return list.Select(x => ToDto(x)!).ToList();
    }

    public static BookingDto? ToDto(Booking? booking)
    {
        if (booking is null)
        {
            return null;
        }
        return new BookingDto(
            booking.Id,
            booking.CustomerId,
            booking.RoomId,
            booking.From,
            booking.To
        );
    }
    
    public static IList<BookingDto>? ToDto(IList<Booking>? list)
    {
        if (list is null)
        {
            return null;
        }

        return list.Select(x => ToDto(x)!).ToList();
    }
    #endregion

    public static void MapCustomerEndpoints(this IEndpointRouteBuilder app, string baseRoute)
    {
        var route = app.MapGroup(baseRoute).WithTags("Customer");

        route.MapGet("", async (IUnitOfWork ouw) =>
            {
                var dtos = ToDto(await ouw.Customers.GetNoTrackingAsync());
                return Results.Ok(dtos);
            })
            .WithName("GetCustomers")
            .Produces<List<CustomerDto>>();
        
        route.MapGet("/{id:int}", async (int id, IUnitOfWork uow) =>
            {
                var dto = ToDto(await uow.Customers.GetByIdAsync(id));
                
                if (dto is null)
                {
                    return Results.Problem(
                        statusCode: StatusCodes.Status404NotFound,
                        title: "Customer not found",
                        detail: $"No Customer with ID {id}");
                }
            
                return Results.Ok(dto);
            })
            .WithName("GetCustomer")
            .Produces<CustomerDto>()
            .ProducesProblem(StatusCodes.Status404NotFound);

        route.MapPut("/{id:int}", async (int id, CustomerDto dto, IUnitOfWork uow) =>
        {
            if (id != dto.Id)
            {
                return Results.Problem(
                    statusCode: StatusCodes.Status400BadRequest,
                    title: "Invalid request",
                    detail: $"The ID in the URL does not match the ID in the request body");
            }
            
            var entity = await uow.Customers.GetByIdAsync(id);

            if (entity is null)
            {
                return Results.Problem(
                    statusCode: StatusCodes.Status404NotFound,
                    title: "Customer not found",
                    detail: $"No Customer found with ID {id}");
            }
            
            entity.LastName = dto.LastName;
            entity.FirstName = dto.FirstName;
            entity.Email = dto.Email;
            entity.CreditCardNumber = dto.CreditCardNumber;

            await uow.SaveChangesAsync();
            return Results.NoContent();
        })
        .WithValidation<CustomerDto>()
        .WithName("UpdateCustomer")
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status404NotFound);

        route.MapPost("", async (CustomerDto dto, IUnitOfWork uow) =>
        {
            if (dto.Id != 0)
            {
                return Results.Problem(
                    statusCode: StatusCodes.Status400BadRequest,
                    title: "Invalid request",
                    detail: "The ID in the request body must be 0");
            }

            var entity = ToEntity(dto);
            await uow.Customers.AddAsync(entity);
            await uow.SaveChangesAsync();

            int id = entity.Id;
            return Results.Created($"{baseRoute}/{id}", await uow.Customers.GetByIdAsync(id));
        })
        .WithValidation<CustomerDto>()
        .WithName("AddCustomer")
        .Produces(StatusCodes.Status201Created)
        .ProducesProblem(StatusCodes.Status400BadRequest);

        route.MapDelete("/{id:int}", async (int id, IUnitOfWork uow) =>
        {
            var entity = await uow.Customers.GetByIdAsync(id);

            if (entity is null)
            {
                return Results.Problem(
                    statusCode: StatusCodes.Status404NotFound,
                    title: "Customer not found",
                    detail: $"No Customer found with ID {id}");
            }

            uow.Customers.Remove(entity);
            await uow.SaveChangesAsync();

            return Results.NoContent();
        })
        .WithName("DeleteCustomer")
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status404NotFound);

        route.MapGet("/{id:int}/bookings", async (int id, IUnitOfWork uow) =>
        {
            var customer = await uow.Customers.GetByIdAsync(id);

            if (customer is null)
            {
                return Results.Problem(
                    statusCode: StatusCodes.Status404NotFound,
                    title: "Customer not found",
                    detail: $"No Customer found with ID {id}");
            }

            var bookings = await uow.Bookings.GetBookingsForCustomerAsync(id);

            return Results.Ok(ToDto(bookings));
        })
        .WithName("GetBookingsForCustomer")
        .Produces<IList<BookingDto>>()
        .ProducesProblem(StatusCodes.Status404NotFound);
    }
}