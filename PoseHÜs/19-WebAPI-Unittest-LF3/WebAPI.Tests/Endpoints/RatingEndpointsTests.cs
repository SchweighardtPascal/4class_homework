namespace WebAPI.Tests.Endpoints;

using System.Net;
using System.Net.Http.Json;

using Core.Contracts;
using Core.Entities;

using FluentAssertions;

using Microsoft.EntityFrameworkCore.ChangeTracking;

using NSubstitute;

using WebAPI.Endpoints;

public class RatingEndpointsTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient        _client;
    private readonly IJokeRepository   _jokeRepo;
    private readonly IRatingRepository _ratingRepo;
    private readonly IUnitOfWork       _uow;

    public RatingEndpointsTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
        _uow    = factory.UnitOfWork;
        _uow.ClearReceivedCalls();

        _ratingRepo = Substitute.For<IRatingRepository>();
        _jokeRepo   = Substitute.For<IJokeRepository>();

        _uow.Ratings.Returns(_ratingRepo);
        _uow.Jokes.Returns(_jokeRepo);
    }

    [Fact]
    public async Task GetRatings_ReturnsOkWithList()
    {
        var joke = new Joke
        {
            Id          = 1,
            Description = "Why did the chicken cross the road?",
            JokeType    = JokeType.Standard,
            Category    = new Category { Id = 1, Description = "Classic" },
            CategoryId  = 1
        };

        var ratings = new List<Rating>
        {
            new()
            {
                Id       = 1,
                JokeId   = 1,
                Joke     = joke,
                Rate     = 5,
                Remark   = "Excellent",
                UserName = "Max"
            },
            new()
            {
                Id       = 2,
                JokeId   = 1,
                Joke     = joke,
                Rate     = 4,
                Remark   = "Pretty good",
                UserName = "Anna"
            }
        };

        _ratingRepo.GetNoTrackingAsync().ReturnsForAnyArgs(ratings);

        var response = await _client.GetAsync("/api/rating");
        var result   = await response.Content.ReadFromJsonAsync<List<RatingDto>>();

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        result.Should().HaveCount(2);

        result[0].Id.Should().Be(1);
        result[0].JokeId.Should().Be(1);
        result[0].Rate.Should().Be(5);
        result[0].Remark.Should().Be("Excellent");
        result[0].UserName.Should().Be("Max");

        result[1].Id.Should().Be(2);
        result[1].JokeId.Should().Be(1);
        result[1].Rate.Should().Be(4);
        result[1].Remark.Should().Be("Pretty good");
        result[1].UserName.Should().Be("Anna");
    }

    [Fact]
    public async Task GetRating_ExistingId_ReturnsOk()
    {
        var rating = new Rating
        {
            Id     = 1,
            JokeId = 1,
            Joke = new Joke
            {
                Id          = 1,
                Description = "Some joke",
                JokeType    = JokeType.Standard,
                Category    = new Category { Id = 1, Description = "Classic" },
                CategoryId  = 1
            },
            Rate     = 5,
            Remark   = "Great",
            UserName = "Max"
        };

        _ratingRepo.GetByIdAsync(1).ReturnsForAnyArgs(rating);

        var response = await _client.GetAsync("/api/rating/1");
        var result   = await response.Content.ReadFromJsonAsync<RatingDto>();

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        result!.Id.Should().Be(1);
        result.JokeId.Should().Be(1);
        result.Rate.Should().Be(5);
        result.Remark.Should().Be("Great");
        result.UserName.Should().Be("Max");
    }

    [Fact]
    public async Task GetRating_NonExistingId_Returns404()
    {
        _ratingRepo.GetByIdAsync(99).ReturnsForAnyArgs((Rating?)null);

        var response = await _client.GetAsync("/api/rating/99");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task PostRating_ValidDto_ReturnsCreated()
    {
        var dto = new RatingDto(0, 1, 5, "Great joke", "Max");

        var joke = new Joke
        {
            Id          = 1,
            Description = "Some joke",
            JokeType    = JokeType.Standard,
            Category    = new Category { Id = 1, Description = "Classic" },
            CategoryId  = 1
        };

        var created = new Rating
        {
            Id       = 1,
            JokeId   = 1,
            Joke     = joke,
            Rate     = 5,
            Remark   = "Great joke",
            UserName = "Max"
        };

        _jokeRepo.GetByIdAsync(1).ReturnsForAnyArgs(joke);

        _ratingRepo.AddAsync(Arg.Any<Rating>())
            .Returns(Task.FromResult<EntityEntry<Rating>>(null!));

        _ratingRepo.GetByIdAsync(Arg.Any<int>()).ReturnsForAnyArgs(created);

        var response = await _client.PostAsJsonAsync("/api/rating", dto);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
    }

    [Fact]
    public async Task PostRating_NonZeroId_ReturnsBadRequest()
    {
        var dto = new RatingDto(5, 1, 5, "Great joke", "Max");

        var response = await _client.PostAsJsonAsync("/api/rating", dto);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task PostRating_InvalidRate_ReturnsValidationProblem()
    {
        var dto = new RatingDto(0, 1, 0, "Great joke", "Max");

        var response = await _client.PostAsJsonAsync("/api/rating", dto);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task PutRating_ValidUpdate_ReturnsNoContent()
    {
        var joke = new Joke
        {
            Id          = 1,
            Description = "Some joke",
            JokeType    = JokeType.Standard,
            Category    = new Category { Id = 1, Description = "Classic" },
            CategoryId  = 1
        };

        var existing = new Rating
        {
            Id       = 1,
            JokeId   = 1,
            Joke     = joke,
            Rate     = 3,
            Remark   = "Old remark",
            UserName = "Max"
        };

        var dto = new RatingDto(1, 1, 5, "Updated remark", "Anna");

        _ratingRepo.GetByIdAsync(1).ReturnsForAnyArgs(existing);
        _jokeRepo.GetByIdAsync(1).ReturnsForAnyArgs(joke);

        var response = await _client.PutAsJsonAsync("/api/rating/1", dto);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        await _uow.Received(1).SaveChangesAsync();
    }

    [Fact]
    public async Task PutRating_IdMismatch_ReturnsBadRequest()
    {
        var dto = new RatingDto(2, 1, 5, "Updated remark", "Anna");

        var response = await _client.PutAsJsonAsync("/api/rating/1", dto);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task PutRating_NotFound_ReturnsBadRequest()
    {
        var dto = new RatingDto(99, 1, 5, "Updated remark", "Anna");

        _ratingRepo.GetByIdAsync(99).ReturnsForAnyArgs((Rating?)null);

        var response = await _client.PutAsJsonAsync("/api/rating/99", dto);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task DeleteRating_Existing_ReturnsNoContent()
    {
        var existing = new Rating
        {
            Id     = 1,
            JokeId = 1,
            Joke = new Joke
            {
                Id          = 1,
                Description = "Some joke",
                JokeType    = JokeType.Standard,
                Category    = new Category { Id = 1, Description = "Classic" },
                CategoryId  = 1
            },
            Rate     = 5,
            Remark   = "Great",
            UserName = "Max"
        };

        _ratingRepo.GetByIdAsync(1).ReturnsForAnyArgs(existing);

        var response = await _client.DeleteAsync("/api/rating/1");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        _ratingRepo.Received(1).Remove(existing);
        await _uow.Received(1).SaveChangesAsync();
    }

    [Fact]
    public async Task DeleteRating_NotFound_ReturnsBadRequest()
    {
        _ratingRepo.GetByIdAsync(99).ReturnsForAnyArgs((Rating?)null);

        var response = await _client.DeleteAsync("/api/rating/99");

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}