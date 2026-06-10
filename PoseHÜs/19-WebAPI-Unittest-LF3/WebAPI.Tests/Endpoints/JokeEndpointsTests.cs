namespace WebAPI.Tests.Endpoints;

using System.Net;
using System.Net.Http.Json;

using Core.Contracts;
using Core.Entities;
using Core.QueryResult;

using FluentAssertions;

using Microsoft.EntityFrameworkCore.ChangeTracking;

using NSubstitute;

using WebAPI.Endpoints;

public class JokeEndpointsTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient      _client;
    private readonly IJokeRepository _jokeRepo;
    private readonly IUnitOfWork     _uow;

    public JokeEndpointsTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
        _uow    = factory.UnitOfWork;
        _uow.ClearReceivedCalls();
        _jokeRepo = Substitute.For<IJokeRepository>();
        _uow.Jokes.Returns(_jokeRepo);
    }

    [Fact]
    public async Task GetJokesOverviews_ReturnsOkWithList()
    {
        var overviews = new List<JokeOverview>
        {
            new(
                1,
                "Why did the scarecrow win an award?",
                "Puns",
                1,
                0,
                0,
                0,
                0
            ),
            new(
                2,
                "I told my computer I needed a break.",
                "Tech",
                0,
                1,
                0,
                0,
                0
            )
        };

        _jokeRepo.GetJokeOverviewsAsync(null)
            .Returns(Task.FromResult<IList<JokeOverview>>(overviews));

        var response = await _client.GetAsync("/api/joke/overview");
        var result   = await response.Content.ReadFromJsonAsync<List<JokeOverview>>();

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        result.Should().HaveCount(2);

        result[0].id.Should().Be(1);
        result[0].description.Should().Be("Why did the scarecrow win an award?");
        result[0].category.Should().Be("Puns");
        result[0].countRate1.Should().Be(1);
        result[0].countRate2.Should().Be(0);

        result[1].id.Should().Be(2);
        result[1].description.Should().Be("I told my computer I needed a break.");
        result[1].category.Should().Be("Tech");
        result[1].countRate1.Should().Be(0);
        result[1].countRate2.Should().Be(1);
    }

    [Fact]
    public async Task GetJokesOverviews_CategoryFilter_ReturnsFilteredList()
    {
        var overviews = new List<JokeOverview>
        {
            new(
                1,
                "Why did the scarecrow win an award?",
                "Puns",
                1,
                0,
                0,
                0,
                0
            )
        };

        _jokeRepo.GetJokeOverviewsAsync(1)
            .Returns(Task.FromResult<IList<JokeOverview>>(overviews));

        var response = await _client.GetAsync("/api/joke/overview?category=1");
        var result   = await response.Content.ReadFromJsonAsync<List<JokeOverview>>();

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        result.Should().HaveCount(1);
        result[0].id.Should().Be(1);
        result[0].category.Should().Be("Puns");
    }


    [Fact]
    public async Task GetJokes_ReturnsOkWithList()
    {
        var category = new Category { Id = 1, Description = "Puns" };

        var jokes = new List<Joke>
        {
            new()
            {
                Id          = 1,
                Description = "Why did the scarecrow win an award?",
                JokeType    = JokeType.Standard,
                Category    = category,
                CategoryId  = category.Id
            },
            new()
            {
                Id          = 2,
                Description = "I told my computer I needed a break.",
                JokeType    = JokeType.Locked,
                Category    = category,
                CategoryId  = category.Id
            }
        };

        _jokeRepo.GetNoTrackingAsync(null, null, nameof(Joke.Category))
            .ReturnsForAnyArgs(jokes);

        var response = await _client.GetAsync("/api/joke");
        var result   = await response.Content.ReadFromJsonAsync<List<JokeDto>>();

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        result.Should().HaveCount(2);

        result[0].Description.Should().Be("Why did the scarecrow win an award?");
        result[0].Category.Should().Be("Puns");
        result[0].JokeType.Should().Be(nameof(JokeType.Standard));

        result[1].Description.Should().Be("I told my computer I needed a break.");
        result[1].Category.Should().Be("Puns");
        result[1].JokeType.Should().Be(nameof(JokeType.Locked));
    }

    [Fact]
    public async Task GetJoke_ExistingId_ReturnsOk()
    {
        var category = new Category { Id = 1, Description = "Dad Jokes" };

        var joke = new Joke
        {
            Id          = 1,
            Description = "I only know 25 letters of the alphabet.",
            JokeType    = JokeType.Standard,
            Category    = category,
            CategoryId  = category.Id
        };

        _jokeRepo.GetByIdAsync(1).ReturnsForAnyArgs(joke);

        var response = await _client.GetAsync("/api/joke/1");
        var result   = await response.Content.ReadFromJsonAsync<JokeDto>();

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        result!.Id.Should().Be(1);
        result.Description.Should().Be("I only know 25 letters of the alphabet.");
        result.JokeType.Should().Be(nameof(JokeType.Standard));
        result.Category.Should().Be("Dad Jokes");
    }

    [Fact]
    public async Task GetJoke_NonExistingId_Returns404()
    {
        _jokeRepo.GetByIdAsync(99).ReturnsForAnyArgs((Joke?)null);

        var response = await _client.GetAsync("/api/joke/99");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task PostJoke_ValidDto_ReturnsCreated()
    {
        var dto = new JokeDto(0, "This is a valid joke text.", nameof(JokeType.Standard), "Puns");

        var category = new Category { Id = 1, Description = "Puns" };
        var created = new Joke
        {
            Id          = 1,
            Description = dto.Description,
            JokeType    = JokeType.Standard,
            Category    = category,
            CategoryId  = category.Id
        };

        _jokeRepo.AddAsync(Arg.Any<Joke>())
            .Returns(Task.FromResult<EntityEntry<Joke>>(null!));

        _jokeRepo.GetByIdAsync(Arg.Any<int>()).ReturnsForAnyArgs(created);

        var response = await _client.PostAsJsonAsync("/api/joke", dto);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
    }

    [Fact]
    public async Task PostJoke_NonZeroId_ReturnsBadRequest()
    {
        var dto = new JokeDto(5, "This is a valid joke text.", nameof(JokeType.Standard), "Puns");

        var response = await _client.PostAsJsonAsync("/api/joke", dto);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task PostJoke_InvalidDescription_ReturnsValidationProblem()
    {
        var dto = new JokeDto(0, "Too short", nameof(JokeType.Standard), "Puns");

        var response = await _client.PostAsJsonAsync("/api/joke", dto);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task PutJoke_ValidUpdate_ReturnsNoContent()
    {
        var existing = new Joke
        {
            Id          = 1,
            Description = "Old joke text",
            JokeType    = JokeType.Standard,
            Category    = new Category { Id = 1, Description = "Puns" },
            CategoryId  = 1
        };

        var dto = new JokeDto(1, "Updated joke text", nameof(JokeType.Locked), "Puns");

        _jokeRepo.GetByIdAsync(1).ReturnsForAnyArgs(existing);

        var response = await _client.PutAsJsonAsync("/api/joke/1", dto);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        await _uow.Received(1).SaveChangesAsync();
    }

    [Fact]
    public async Task PutJoke_IdMismatch_ReturnsBadRequest()
    {
        var dto = new JokeDto(2, "Updated joke text", nameof(JokeType.Standard), "Puns");

        var response = await _client.PutAsJsonAsync("/api/joke/1", dto);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task PutJoke_NotFound_ReturnsBadRequest()
    {
        var dto = new JokeDto(99, "Updated joke text", nameof(JokeType.Standard), "Puns");

        _jokeRepo.GetByIdAsync(99).ReturnsForAnyArgs((Joke?)null);

        var response = await _client.PutAsJsonAsync("/api/joke/99", dto);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task DeleteJoke_Existing_ReturnsNoContent()
    {
        var existing = new Joke
        {
            Id          = 1,
            Description = "Joke to delete",
            JokeType    = JokeType.Standard,
            Category    = new Category { Id = 1, Description = "Puns" },
            CategoryId  = 1
        };

        _jokeRepo.GetByIdAsync(1).ReturnsForAnyArgs(existing);

        var response = await _client.DeleteAsync("/api/joke/1");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        _jokeRepo.Received(1).Remove(existing);
        await _uow.Received(1).SaveChangesAsync();
    }

    [Fact]
    public async Task DeleteJoke_NotFound_ReturnsBadRequest()
    {
        _jokeRepo.GetByIdAsync(99).ReturnsForAnyArgs((Joke?)null);

        var response = await _client.DeleteAsync("/api/joke/99");

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}