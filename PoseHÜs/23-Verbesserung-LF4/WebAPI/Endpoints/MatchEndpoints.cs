namespace WebAPI.Endpoints;

using System;
using System.Collections.Generic;
using System.Linq;

using Core.Contracts;
using Core.QueryResult;

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.Identity.Client.Utils;

using WebAPI.Filters;

public static class MatchEndpoints
{
    public static void MapMatchEndpoints(this IEndpointRouteBuilder app, string baseRoute)
    {
        //Comment back to enable authorization
        var routeRead = app
            .MapGroup(baseRoute)
            .WithTags("Matches");
        /*.RequireAuthorization(Settings.AdminOrUserPolicyName)
        .ProducesProblem(StatusCodes.Status401Unauthorized)
        .ProducesProblem(StatusCodes.Status403Forbidden)*/

        var routeAdmin = app
            .MapGroup(baseRoute)
            .WithTags("Matches");
        //.RequireAuthorization(Settings.AdminPolicyName);

        routeRead.MapGet("", async (
                [FromQuery(Name = "playerName")] string? playerName,
                [FromQuery(Name = "tournament")] string? tournament,
                IUnitOfWork                              uow) =>
            {
                if (string.IsNullOrEmpty(playerName) && string.IsNullOrEmpty(tournament))
                    return Results.Problem(
                        statusCode: StatusCodes.Status400BadRequest,
                        title: "Invalid request",
                        detail: "Either player name or tournament must be provided"
                    );

                var matches = await uow.Matches.GetMatchesAsync(playerName, tournament);
                return Results.Ok(matches.Select(uow.Matches.ConvertMatch).ToList());
            })
            .WithName("GetMatches")
            .Produces<List<MatchResultDto>>()
            .ProducesProblem(StatusCodes.Status400BadRequest);


        routeRead.MapGet("/{id:int}", async (int id, IUnitOfWork uow) =>
            {
                var entity = await uow.Matches.GetByIdAsync(id);
                if (entity is null)
                    return Results.Problem(
                        statusCode: StatusCodes.Status404NotFound,
                        title: "Match not found",
                        detail: $"No match found with ID {id}");

                return Results.Ok(uow.Matches.ConvertMatch(entity));
            })
            .WithName("GetMatch")
            .Produces<MatchResultDto>()
            .ProducesProblem(StatusCodes.Status404NotFound);

        routeAdmin.MapPost("", async (MatchResultDto dto, IUnitOfWork uow) =>
            {
                if (dto.Id != 0)
                    return Results.Problem(
                        statusCode: StatusCodes.Status400BadRequest,
                        title: "Invalid request",
                        detail: "The ID in the request body must be 0");

                using var transaction = await uow.BeginTransactionAsync();
                var       entity      = await uow.Matches.AddMatchAsync(dto);

                await transaction.CommitTransactionAsync();

                return Results.Created(
                    $"{baseRoute}/{entity.Id}",
                    uow.Matches.ConvertMatch(await uow.Matches.GetByIdAsync(entity.Id)));
            })
            .WithValidation<MatchResultDto>()
            .WithName("AddMatch")
            .Produces<MatchResultDto>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest);

        routeAdmin.MapPut("/{id:int}", async (int id, MatchResultDto dto, IUnitOfWork uow) =>
            {
                var entity = await uow.Matches.GetByIdAsync(id);
                if (entity is null)
                    return Results.Problem(
                        statusCode: StatusCodes.Status404NotFound,
                        title: "Match not found",
                        detail: $"No match found with ID {id}");

                using var transaction = await uow.BeginTransactionAsync();
                await uow.Matches.UpdateMatchAsync(dto);
                await transaction.CommitTransactionAsync();

                return Results.NoContent();
            })
            .WithValidation<MatchResultDto>()
            .WithName("ModifyMatch")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status400BadRequest);

        routeAdmin.MapDelete("/{id:int}", async (int id, IUnitOfWork uow) =>
            {
                try
                {
                    using var transaction = await uow.BeginTransactionAsync();
                    var       entity      = await uow.Matches.GetByIdAsync(id);
                    if (entity is null)
                        return Results.Problem(
                            statusCode: StatusCodes.Status404NotFound,
                            title: "Match not found",
                            detail: $"No match found with ID {id}");

                    await uow.Matches.DeleteMatchAsync(id);
                    await transaction.CommitTransactionAsync();
                }
                catch (InvalidOperationException ex)
                {
                    return Results.Problem(
                        statusCode: StatusCodes.Status400BadRequest,
                        title: "Cannot delete match",
                        detail: ex.Message);
                }

                return Results.NoContent();
            })
            .WithName("DeleteTournament")
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status204NoContent);
    }
}