using System.Net;
using System.Net.Http.Json;

using Core.Contracts;
using Core.Entities;
using Core.QueryResult;

using FluentAssertions;

using Microsoft.EntityFrameworkCore.ChangeTracking;

using NSubstitute;

using WebAPI.Endpoints;

namespace WebAPI.Tests.Endpoints;

public class StatementEndpointsTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient           _client;
    private readonly IUnitOfWork          _uow;
    private readonly IStatementRepository _statementRepo;

    public StatementEndpointsTests(CustomWebApplicationFactory factory)
    {
        _client       = factory.CreateClient();
        _uow          = factory.UnitOfWork;
        _uow.ClearReceivedCalls();
        _statementRepo = Substitute.For<IStatementRepository>();
        _uow.Statements.Returns(_statementRepo);
    }

    [Fact]
    public async Task GetStatements_ReturnsOkWithList()
    {
        var statements = new List<Statement>
        {
            new()
            {
                Id = 1,
                Description = "Statement one",
                Politician = "Max Mustermann",
                StatementType = StatementType.Standard,
                Category = new Category { Id = 1, Description = "Politics" }
            },
            new()
            {
                Id = 2,
                Description = "Statement two",
                Politician = "Anna Schmidt",
                StatementType = StatementType.Locked,
                Category = new Category { Id = 2, Description = "Economy" }
            }
        };
        _statementRepo.GetNoTrackingAsync(null, null, nameof(Statement.Category)).ReturnsForAnyArgs(statements);

        var response = await _client.GetAsync("/api/statement");
        var result   = await response.Content.ReadFromJsonAsync<List<StatementDto>>();

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        result.Should().HaveCount(2);
        result[0].Category.Should().Be("Politics");
        result[1].StatementType.Should().Be("Locked");
    }

    [Fact]
    public async Task GetStatementOverview_ReturnsOkWithList()
    {
        var overviews = new List<StatementOverview>
        {
            new(1, "Statement one", "Max Mustermann", "Politics", 1, 2, 3, 4, 5),
            new(2, "Statement two", "Anna Schmidt", "Economy", 0, 0, 1, 0, 0)
        };
        _statementRepo.GetStatementOverviewsAsync(2).ReturnsForAnyArgs(overviews);

        var response = await _client.GetAsync("/api/statement/overview?category=2");
        var result   = await response.Content.ReadFromJsonAsync<List<StatementOverview>>();

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        result.Should().HaveCount(2);
        result[0].Category.Should().Be("Politics");
        await _statementRepo.Received(1).GetStatementOverviewsAsync(2);
    }

    [Fact]
    public async Task GetStatementOverview_WithoutCategory_ReturnsOk()
    {
        var overviews = new List<StatementOverview>
        {
            new(1, "Statement one", "Max Mustermann", "Politics", 1, 2, 3, 4, 5)
        };
        _statementRepo.GetStatementOverviewsAsync(null).ReturnsForAnyArgs(overviews);

        var response = await _client.GetAsync("/api/statement/overview");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        await _statementRepo.Received(1).GetStatementOverviewsAsync(null);
    }

    [Fact]
    public async Task GetStatement_ExistingId_ReturnsOk()
    {
        var statement = new Statement
        {
            Id = 1,
            Description = "Statement one",
            Politician = "Max Mustermann",
            StatementType = StatementType.Standard,
            Category = new Category { Id = 1, Description = "Politics" }
        };
        _statementRepo.GetByIdAsync(1, nameof(Statement.Category)).ReturnsForAnyArgs(statement);

        var response = await _client.GetAsync("/api/statement/1");
        var result   = await response.Content.ReadFromJsonAsync<StatementDto>();

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        result!.Id.Should().Be(1);
        result.Category.Should().Be("Politics");
    }

    [Fact]
    public async Task GetStatement_NonExistingId_Returns404()
    {
        _statementRepo.GetByIdAsync(99, nameof(Statement.Category)).ReturnsForAnyArgs((Statement?)null);

        var response = await _client.GetAsync("/api/statement/99");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task PostStatement_ValidDto_ReturnsCreated()
    {
        var dto = new StatementDto(0, "This is a valid statement", "Standard", "Politics", "Max Mustermann");
        Statement? addedEntity = null;
        var created = new Statement
        {
            Id = 1,
            Description = dto.Description,
            Politician = dto.Politician,
            StatementType = StatementType.Standard,
            Category = new Category { Id = 1, Description = "Politics" }
        };

        _statementRepo.AddAsync(Arg.Any<Statement>())
            .Returns(ci =>
            {
                var entity = ci.Arg<Statement>();
                addedEntity = entity;
                entity.Id = 1;
                return Task.FromResult<EntityEntry<Statement>>(null!);
            });
        _statementRepo.GetByIdAsync(1).ReturnsForAnyArgs(created);

        var response = await _client.PostAsJsonAsync("/api/statement", dto);
        var result   = await response.Content.ReadFromJsonAsync<StatementDto>();

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        result!.Id.Should().Be(1);
        result.Category.Should().Be("Politics");
        addedEntity.Should().NotBeNull();
        addedEntity!.Description.Should().Be(dto.Description);
        addedEntity.Created.Should().NotBe(default);
    }

    [Fact]
    public async Task PostStatement_NonZeroId_ReturnsBadRequest()
    {
        var dto = new StatementDto(5, "This is a valid statement", "Standard", "Politics", "Max Mustermann");

        var response = await _client.PostAsJsonAsync("/api/statement", dto);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task PostStatement_InvalidDescription_ReturnsValidationProblem()
    {
        var dto = new StatementDto(0, "Too short", "Standard", "Politics", "Max Mustermann");

        var response = await _client.PostAsJsonAsync("/api/statement", dto);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task PutStatement_ValidUpdate_ReturnsNoContent()
    {
        var existing = new Statement
        {
            Id = 1,
            Description = "Old description",
            Politician = "Old politician",
            StatementType = StatementType.Standard,
            Category = new Category { Id = 1, Description = "Politics" }
        };
        var dto = new StatementDto(1, "This is an updated statement", "Locked", "Politics", "New politician");
        _statementRepo.GetByIdAsync(1).ReturnsForAnyArgs(existing);

        var response = await _client.PutAsJsonAsync("/api/statement/1", dto);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        existing.Description.Should().Be(dto.Description);
        existing.Politician.Should().Be(dto.Politician);
        existing.StatementType.Should().Be(StatementType.Locked);
        existing.Modified.Should().NotBeNull();
        await _uow.Received(1).SaveChangesAsync();
    }

    [Fact]
    public async Task PutStatement_IdMismatch_ReturnsBadRequest()
    {
        var dto = new StatementDto(2, "This is an updated statement", "Locked", "Politics", "New politician");

        var response = await _client.PutAsJsonAsync("/api/statement/1", dto);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task PutStatement_NotFound_ReturnsBadRequest()
    {
        var dto = new StatementDto(99, "This is an updated statement", "Locked", "Politics", "New politician");
        _statementRepo.GetByIdAsync(99).ReturnsForAnyArgs((Statement?)null);

        var response = await _client.PutAsJsonAsync("/api/statement/99", dto);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task PutStatement_InvalidDescription_ReturnsValidationProblem()
    {
        var dto = new StatementDto(1, "Too short", "Locked", "Politics", "New politician");

        var response = await _client.PutAsJsonAsync("/api/statement/1", dto);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task PutStatement_InvalidStatementType_ReturnsBadRequest()
    {
        var dto = new StatementDto(1, "This is an updated statement", "NotAType", "Politics", "New politician");

        var response = await _client.PutAsJsonAsync("/api/statement/1", dto);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task DeleteStatement_Existing_ReturnsNoContent()
    {
        var existing = new Statement
        {
            Id = 1,
            Description = "Statement one",
            Politician = "Max Mustermann",
            StatementType = StatementType.Standard,
            Category = new Category { Id = 1, Description = "Politics" }
        };
        _statementRepo.GetByIdAsync(1).ReturnsForAnyArgs(existing);

        var response = await _client.DeleteAsync("/api/statement/1");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        _statementRepo.Received(1).Remove(existing);
        await _uow.Received(1).SaveChangesAsync();
    }

    [Fact]
    public async Task DeleteStatement_NotFound_ReturnsBadRequest()
    {
        _statementRepo.GetByIdAsync(99).ReturnsForAnyArgs((Statement?)null);

        var response = await _client.DeleteAsync("/api/statement/99");

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}
