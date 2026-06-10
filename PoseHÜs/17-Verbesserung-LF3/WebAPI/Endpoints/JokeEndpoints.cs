namespace WebAPI.Endpoints;

using Core.Contracts;
using Core.Entities;
using Core.QueryResult;

using Microsoft.AspNetCore.Mvc;

using WebAPI.Filters;

public record JokeDto(
    int Id,
    string Description,
    string JokeType,
    string Category
);

public static class JokeEndpoints
{
    #region Dto-Entity Mapping

    private static Joke ToEntity(JokeDto dto)
    {
        return new Joke()
        {
            Id          = dto.Id,
            Description = dto.Description,
            JokeType = Enum.Parse<JokeType>(dto.JokeType),
        };
    }

    private static JokeDto? ToDto(Joke? entity)
    {
        if (entity is null)
        {
            return null;
        }

        return new JokeDto(
            entity.Id,
            entity.Description,
            entity.JokeType.ToString(),
            entity.Category.Description
        );
    }

    private static IList<JokeDto>? ToDto(IList<Joke>? list)
    {
        if (list is null)
        {
            return null;
        }

        return list.Select(x => ToDto(x)!).ToList();
    }

    #endregion


    public static void MapJokeEndpoints(this IEndpointRouteBuilder app, string baseRoute)
    {
        var route = app.MapGroup(baseRoute).WithTags("Joke");

        route.MapGet("", async (IUnitOfWork uow) =>
            {
                var dtos = ToDto(await uow.Jokes.GetNoTrackingAsync(null, null, nameof(Joke.Category)));
                return Results.Ok(dtos);
            })
            .WithName("GetJokes")
            .Produces<List<JokeDto>>(StatusCodes.Status200OK);
        
        route.MapGet("overview", async ([FromQuery(Name = "category")] int? category, IUnitOfWork uow) =>
            {
                var dtos = await uow.Jokes.GetJokeOverviewsAsync(category);
                return Results.Ok(dtos);
            })
            .WithName("GetJokesOverviews")
            .Produces<IList<JokeOverview>>(StatusCodes.Status200OK);


        route.MapGet("/{id:int}", async (int id, IUnitOfWork uow) =>
            {
                var dto = ToDto(await uow.Jokes.GetByIdAsync(id, nameof(Joke.Category)));

                if (dto is null)
                {
                    return Results.Problem(
                        statusCode: StatusCodes.Status404NotFound,
                        title: "Joke not found",
                        detail: $"No Joke found with ID {id}");
                }

                return Results.Ok(dto);
            })
            .WithName("GetJoke")
            .Produces<JokeDto>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status404NotFound);

        route.MapPut("/{id:int}", async (int id, JokeDto dto, IUnitOfWork uow) =>
            {
                if (id != dto.Id)
                {
                    return Results.Problem(
                        statusCode: StatusCodes.Status400BadRequest,
                        title: "Invalid request",
                        detail: "The ID in the URL does not match the ID in the request body");
                }

                var entity = await uow.Jokes.GetByIdAsync(id);

                if (entity is null)
                {
                    return Results.Problem(
                        statusCode: StatusCodes.Status400BadRequest,
                        title: "Joke not found",
                        detail: $"No Joke found with ID {id}");
                }

                var updatedEntity = ToEntity(dto);
                
                entity.Description = updatedEntity.Description;
                entity.JokeType = updatedEntity.JokeType;
                entity.Modified = DateTime.UtcNow;

                await uow.SaveChangesAsync();

                return Results.NoContent();
            })
            .WithName("UpdateJoke")
            .WithValidation<JokeDto>()
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound);


        route.MapPost("", async (JokeDto dto, IUnitOfWork uow) =>
            {
                if (dto.Id != 0)
                {
                    return Results.Problem(
                        statusCode: StatusCodes.Status400BadRequest,
                        title: "Invalid request",
                        detail: "The ID in the request body must be 0");
                }

                var entity = ToEntity(dto);
                entity.Created =  DateTime.UtcNow;

                await uow.Jokes.AddAsync(entity);

                await uow.SaveChangesAsync();

                int id = entity.Id;

                return Results.Created($"{baseRoute}/{id}", ToDto(await uow.Jokes.GetByIdAsync(id)));
            })
            .WithValidation<JokeDto>()
            .WithName("AddJoke")
            .Produces(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest);

        route.MapDelete("/{id:int}", async (int id, IUnitOfWork uow) =>
            {
                var entity = await uow.Jokes.GetByIdAsync(id);

                if (entity is null)
                {
                    return Results.Problem(
                        statusCode: StatusCodes.Status400BadRequest,
                        title: "Joke not found",
                        detail: $"No Joke found with ID {id}");
                }

                uow.Jokes.Remove(entity);

                await uow.SaveChangesAsync();

                return Results.NoContent();
            })
            .WithName("DeleteJoke")
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status204NoContent);
    }
}