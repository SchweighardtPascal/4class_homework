using System.Net;
using System.Net.Http.Json;

using Core.Contracts;
using Core.Entities;

using FluentAssertions;

using Microsoft.EntityFrameworkCore.ChangeTracking;

using NSubstitute;

using WebAPI.Endpoints;

namespace WebAPI.Tests.Endpoints;

public class RatingEndpointsTests : IClassFixture<CustomWebApplicationFactory>
{
	private readonly HttpClient        _client;
	private readonly IUnitOfWork       _uow;
	private readonly IRatingRepository _ratingRepo;

	public RatingEndpointsTests(CustomWebApplicationFactory factory)
	{
		_client     = factory.CreateClient();
		_uow        = factory.UnitOfWork;
		_uow.ClearReceivedCalls();
		_ratingRepo = Substitute.For<IRatingRepository>();
		_uow.Ratings.Returns(_ratingRepo);
	}

	[Fact]
	public async Task GetRatings_ReturnsOkWithList()
	{
		var ratings = new List<Rating>
		{
			new() { Id = 1, StatementId = 10, Rate = 5, Remark = "Great", UserName = "alice" },
			new() { Id = 2, StatementId = 11, Rate = 3, Remark = "Okay", UserName = "bob" }
		};
		_ratingRepo.GetNoTrackingAsync().ReturnsForAnyArgs(ratings);

		var response = await _client.GetAsync("/api/rating");
		var result   = await response.Content.ReadFromJsonAsync<List<RatingDto>>();

		response.StatusCode.Should().Be(HttpStatusCode.OK);
		result.Should().HaveCount(2);
		result![0].Rate.Should().Be(5);
		result![1].UserName.Should().Be("bob");
	}

	[Fact]
	public async Task GetRating_ExistingId_ReturnsOk()
	{
		var rating = new Rating { Id = 1, StatementId = 10, Rate = 4, Remark = "Good", UserName = "alice" };
		_ratingRepo.GetByIdAsync(1).ReturnsForAnyArgs(rating);

		var response = await _client.GetAsync("/api/rating/1");
		var result   = await response.Content.ReadFromJsonAsync<RatingDto>();

		response.StatusCode.Should().Be(HttpStatusCode.OK);
		result!.Id.Should().Be(1);
		result.Rate.Should().Be(4);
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
		var dto = new RatingDto(0, 10, 4, "Good", "alice");
		var statement = new Statement
		{
			Id = 10,
			Description = "This is a valid statement",
			Politician = "Jane Doe",
			StatementType = StatementType.Standard,
			Category = new Category { Id = 3, Description = "Politics" }
		};
		var created = new Rating { Id = 1, StatementId = 10, Rate = 4, Remark = "Good", UserName = "alice" };
		Rating? addedEntity = null;

		_uow.Statements.GetByIdAsync(10).ReturnsForAnyArgs(statement);
		_ratingRepo.AddAsync(Arg.Any<Rating>())
			.Returns(ci =>
			{
				var entity = ci.Arg<Rating>();
				addedEntity = entity;
				entity.Id = 1;
				return Task.FromResult<EntityEntry<Rating>>(null!);
			});
		_ratingRepo.GetByIdAsync(1).ReturnsForAnyArgs(created);

		var response = await _client.PostAsJsonAsync("/api/rating", dto);
		var result   = await response.Content.ReadFromJsonAsync<RatingDto>();

		response.StatusCode.Should().Be(HttpStatusCode.Created);
		result!.Id.Should().Be(1);
		result.StatementId.Should().Be(10);
		addedEntity.Should().NotBeNull();
		addedEntity!.Rate.Should().Be(4);
		addedEntity.UserName.Should().Be("alice");
	}

	[Fact]
	public async Task PostRating_NonZeroId_ReturnsBadRequest()
	{
		var dto = new RatingDto(5, 10, 4, "Good", "alice");

		var response = await _client.PostAsJsonAsync("/api/rating", dto);

		response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
	}

	[Fact]
	public async Task PostRating_InvalidRate_ReturnsValidationProblem()
	{
		var dto = new RatingDto(0, 10, 6, "Good", "alice");
		_uow.Statements.GetByIdAsync(10).ReturnsForAnyArgs(new Statement
		{
			Id = 10,
			Description = "This is a valid statement",
			Politician = "Jane Doe",
			StatementType = StatementType.Standard,
			Category = new Category { Id = 3, Description = "Politics" }
		});

		var response = await _client.PostAsJsonAsync("/api/rating", dto);

		response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
	}

	[Fact]
	public async Task PostRating_InvalidUserName_ReturnsValidationProblem()
	{
		var dto = new RatingDto(0, 10, 4, "Good", "a");
		_uow.Statements.GetByIdAsync(10).ReturnsForAnyArgs(new Statement
		{
			Id = 10,
			Description = "This is a valid statement",
			Politician = "Jane Doe",
			StatementType = StatementType.Standard,
			Category = new Category { Id = 3, Description = "Politics" }
		});

		var response = await _client.PostAsJsonAsync("/api/rating", dto);

		response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
	}

	[Fact]
	public async Task PostRating_UnknownStatement_ReturnsBadRequest()
	{
		var dto = new RatingDto(0, 99, 4, "Good", "alice");
		_uow.Statements.GetByIdAsync(99).ReturnsForAnyArgs((Statement?)null);

		var response = await _client.PostAsJsonAsync("/api/rating", dto);

		response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
	}

	[Fact]
	public async Task PutRating_ValidUpdate_ReturnsNoContent()
	{
		var existing = new Rating { Id = 1, StatementId = 10, Rate = 2, Remark = "Old", UserName = "alice" };
		var dto      = new RatingDto(1, 10, 5, "Updated", "bob");

		_ratingRepo.GetByIdAsync(1).ReturnsForAnyArgs(existing);
		_uow.Statements.GetByIdAsync(10).ReturnsForAnyArgs(new Statement
		{
			Id = 10,
			Description = "This is a valid statement",
			Politician = "Jane Doe",
			StatementType = StatementType.Standard,
			Category = new Category { Id = 3, Description = "Politics" }
		});

		var response = await _client.PutAsJsonAsync("/api/rating/1", dto);

		response.StatusCode.Should().Be(HttpStatusCode.NoContent);
		existing.StatementId.Should().Be(10);
		existing.Rate.Should().Be(5);
		existing.Remark.Should().Be("Updated");
		existing.UserName.Should().Be("bob");
		await _uow.Received(1).SaveChangesAsync();
	}

	[Fact]
	public async Task PutRating_IdMismatch_ReturnsBadRequest()
	{
		var dto = new RatingDto(2, 10, 5, "Updated", "bob");

		var response = await _client.PutAsJsonAsync("/api/rating/1", dto);

		response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
	}

	[Fact]
	public async Task PutRating_NotFound_ReturnsBadRequest()
	{
		var dto = new RatingDto(99, 10, 5, "Updated", "bob");
		_ratingRepo.GetByIdAsync(99).ReturnsForAnyArgs((Rating?)null);

		var response = await _client.PutAsJsonAsync("/api/rating/99", dto);

		response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
	}

	[Fact]
	public async Task PutRating_UnknownStatement_ReturnsBadRequest()
	{
		var existing = new Rating { Id = 1, StatementId = 10, Rate = 2, Remark = "Old", UserName = "alice" };
		var dto      = new RatingDto(1, 99, 5, "Updated", "bob");

		_ratingRepo.GetByIdAsync(1).ReturnsForAnyArgs(existing);
		_uow.Statements.GetByIdAsync(99).ReturnsForAnyArgs((Statement?)null);

		var response = await _client.PutAsJsonAsync("/api/rating/1", dto);

		response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
	}

	[Fact]
	public async Task PutRating_InvalidRate_ReturnsValidationProblem()
	{
		var dto = new RatingDto(1, 10, 6, "Updated", "bob");

		var response = await _client.PutAsJsonAsync("/api/rating/1", dto);

		response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
	}

	[Fact]
	public async Task PutRating_InvalidUserName_ReturnsValidationProblem()
	{
		var dto = new RatingDto(1, 10, 4, "Updated", "a");

		var response = await _client.PutAsJsonAsync("/api/rating/1", dto);

		response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
	}

	[Fact]
	public async Task DeleteRating_Existing_ReturnsNoContent()
	{
		var existing = new Rating { Id = 1, StatementId = 10, Rate = 4, Remark = "Good", UserName = "alice" };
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

