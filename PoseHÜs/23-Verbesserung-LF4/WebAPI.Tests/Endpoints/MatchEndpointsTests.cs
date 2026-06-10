namespace WebAPI.Tests.Endpoints;

using System.Net;
using System.Net.Http.Json;

using Core.Entities;
using Core.QueryResult;

using FluentAssertions;

using NSubstitute;

public class MatchEndpointsTests : IClassFixture<CustomWebApplicationFactory>
{
    private const    string                      BaseUrl = "/api/matches";
    private readonly HttpClient                  _client;
    private readonly CustomWebApplicationFactory _factory;

    public MatchEndpointsTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _factory.Reset();
        _client = factory.CreateClient();
    }

    private void AsAdmin()
    {
        _factory.TestAuth.Roles = [Settings.KeycloakAdminRoleName];
    }

    private void AsUser()
    {
        _factory.TestAuth.Roles = [Settings.KeycloakUserRoleName];
    }

    private void AsUnauthenticated()
    {
        _factory.TestAuth.IsAuthenticated = false;
    }

    private static string MatchUrl(int id)
    {
        return $"{BaseUrl}/{id}";
    }

    private static Match MakeMatch(int id)
    {
        return new Match
        {
            Id         = id,
            Tournament = "Test Tournament",
            PlayerA    = "Alice",
            PlayerB    = "Bob",
            Date       = new DateOnly(2024, 6, 1),
            Result     = null,
            Remark     = null
        };
    }

    private static MatchResultDto MakeDto(int id, MatchResult? result = null)
    {
        return new MatchResultDto(id, "Test Tournament", "Alice", "Bob", new DateOnly(2024, 6, 1), result, null, [], []);
    }

    // ─── GET /api/matches ─────────────────────────────────────────────────────

    [Fact]
    public async Task GetAll_ReturnsOkWithList_WhenPlayerFilterProvided()
    {
        AsUser();
        var matches = new List<Match> { MakeMatch(1), MakeMatch(2) };
        _factory.MatchRepository.GetMatchesAsync("Alice", null).Returns(matches);
        _factory.MatchRepository.ConvertMatch(Arg.Any<Match?>())
            .Returns(x => x.ArgAt<Match?>(0) is Match m ? MakeDto(m.Id) : null);

        var response = await _client.GetAsync($"{BaseUrl}?player=Alice");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<List<MatchResultDto>>();
        result.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetAll_ReturnsEmptyList_WhenNoMatchesForTournament()
    {
        AsUser();
        _factory.MatchRepository.GetMatchesAsync(null, "Test Tournament").Returns(new List<Match>());

        var response = await _client.GetAsync($"{BaseUrl}?tournament=Test+Tournament");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<List<MatchResultDto>>();
        result.Should().BeEmpty();
    }

    [Fact]
    public async Task GetAll_Returns400_WhenNeitherPlayerNorTournamentSpecified()
    {
        AsUser();

        var response = await _client.GetAsync(BaseUrl);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetAll_Returns401_WhenNotAuthenticated()
    {
        AsUnauthenticated();

        var response = await _client.GetAsync(BaseUrl);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetAll_Returns403_WhenMissingRole()
    {
        _factory.TestAuth.Roles = [];

        var response = await _client.GetAsync(BaseUrl);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    // ─── GET /api/matches/{id} ────────────────────────────────────────────────

    [Fact]
    public async Task GetById_ReturnsOk_WhenExists()
    {
        AsUser();
        var entity = MakeMatch(1);
        _factory.MatchRepository.GetByIdAsync(1, Arg.Any<string[]>()).Returns(entity);
        _factory.MatchRepository.ConvertMatch(entity).Returns(MakeDto(1));

        var response = await _client.GetAsync(MatchUrl(1));

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<MatchResultDto>();
        result!.Id.Should().Be(1);
        result.PlayerA.Should().Be("Alice");
    }

    [Fact]
    public async Task GetById_Returns404_WhenNotFound()
    {
        AsUser();
        _factory.MatchRepository.GetByIdAsync(999, Arg.Any<string[]>()).Returns((Match?)null);

        var response = await _client.GetAsync(MatchUrl(999));

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetById_Returns401_WhenNotAuthenticated()
    {
        AsUnauthenticated();

        var response = await _client.GetAsync(MatchUrl(1));

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetById_Returns403_WhenMissingRole()
    {
        _factory.TestAuth.Roles = [];

        var response = await _client.GetAsync(MatchUrl(1));

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    // ─── POST /api/matches ────────────────────────────────────────────────────

    [Fact]
    public async Task Create_Returns201_WhenValidRequest()
    {
        AsAdmin();
        var dto     = MakeDto(0);
        var created = MakeMatch(10);
        _factory.MatchRepository.AddMatchAsync(Arg.Any<MatchResultDto>()).Returns(created);
        _factory.MatchRepository.GetByIdAsync(10, Arg.Any<string[]>()).Returns(created);
        _factory.MatchRepository.ConvertMatch(created).Returns(MakeDto(10));

        var response = await _client.PostAsJsonAsync(BaseUrl, dto);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var result = await response.Content.ReadFromJsonAsync<MatchResultDto>();
        result!.Id.Should().Be(10);
    }

    [Fact]
    public async Task Create_Returns400_WhenIdNotZero()
    {
        AsAdmin();
        var dto = MakeDto(5);

        var response = await _client.PostAsJsonAsync(BaseUrl, dto);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Create_Returns400_WhenPlayerATooLong()
    {
        AsAdmin();
        var dto = new MatchResultDto(0, "T", new string('x', 201), "Bob", new DateOnly(2024, 1, 1), null, null, [], []);

        var response = await _client.PostAsJsonAsync(BaseUrl, dto);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Create_Returns400_WhenRemarkTooLong()
    {
        AsAdmin();
        var dto = new MatchResultDto(0, "T", "Alice", "Bob", new DateOnly(2024, 1, 1), null, new string('x', 201), [], []);

        var response = await _client.PostAsJsonAsync(BaseUrl, dto);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Create_Returns403_WhenNotAdmin()
    {
        AsUser();
        var dto = MakeDto(0);

        var response = await _client.PostAsJsonAsync(BaseUrl, dto);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Create_Returns401_WhenNotAuthenticated()
    {
        AsUnauthenticated();
        var dto = MakeDto(0);

        var response = await _client.PostAsJsonAsync(BaseUrl, dto);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    // ─── PUT /api/matches/{id} ────────────────────────────────────────────────

    [Fact]
    public async Task Update_Returns204_WhenValid()
    {
        AsAdmin();
        var entity = MakeMatch(1);
        _factory.MatchRepository.GetByIdAsync(1, Arg.Any<string[]>()).Returns(entity);
        var dto = MakeDto(1, MatchResult.WonA);

        var response = await _client.PutAsJsonAsync(MatchUrl(1), dto);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        await _factory.MatchRepository.Received(1).UpdateMatchAsync(Arg.Any<MatchResultDto>());
    }

    [Fact]
    public async Task Update_Returns404_WhenMatchNotFound()
    {
        AsAdmin();
        _factory.MatchRepository.GetByIdAsync(999, Arg.Any<string[]>()).Returns((Match?)null);
        var dto = MakeDto(999);

        var response = await _client.PutAsJsonAsync(MatchUrl(999), dto);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Update_Returns403_WhenNotAdmin()
    {
        AsUser();
        var dto = MakeDto(1);

        var response = await _client.PutAsJsonAsync(MatchUrl(1), dto);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Update_Returns401_WhenNotAuthenticated()
    {
        AsUnauthenticated();
        var dto = MakeDto(1);

        var response = await _client.PutAsJsonAsync(MatchUrl(1), dto);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    // ─── DELETE /api/matches/{id} ─────────────────────────────────────────────

    [Fact]
    public async Task Delete_Returns204_WhenValid()
    {
        AsAdmin();
        _factory.MatchRepository.GetByIdAsync(1, Arg.Any<string[]>()).Returns(MakeMatch(1));

        var response = await _client.DeleteAsync(MatchUrl(1));

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        await _factory.MatchRepository.Received(1).DeleteMatchAsync(1);
    }

    [Fact]
    public async Task Delete_Returns404_WhenMatchNotFound()
    {
        AsAdmin();
        _factory.MatchRepository.GetByIdAsync(999, Arg.Any<string[]>()).Returns((Match?)null);

        var response = await _client.DeleteAsync(MatchUrl(999));

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Delete_Returns400_WhenDeleteFails()
    {
        AsAdmin();
        _factory.MatchRepository.GetByIdAsync(1, Arg.Any<string[]>()).Returns(MakeMatch(1));
        _factory.MatchRepository
            .DeleteMatchAsync(1)
            .Returns(Task.FromException(new InvalidOperationException("Cannot delete match with results")));

        var response = await _client.DeleteAsync(MatchUrl(1));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Delete_Returns403_WhenNotAdmin()
    {
        AsUser();

        var response = await _client.DeleteAsync(MatchUrl(1));

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Delete_Returns401_WhenNotAuthenticated()
    {
        AsUnauthenticated();

        var response = await _client.DeleteAsync(MatchUrl(1));

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}