using System.Net;
using System.Net.Http.Json;

using Core.Contracts;
using Core.Entities;

using FluentAssertions;

using Microsoft.EntityFrameworkCore.ChangeTracking;

using NSubstitute;

using WebAPI.Endpoints;

namespace WebAPI.Tests.Endpoints;

public class CategoryEndpointsTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient           _client;
    private readonly IUnitOfWork          _uow;
    private readonly ICategoryRepository  _categoryRepo;

    public CategoryEndpointsTests(CustomWebApplicationFactory factory)
    {
        _client       = factory.CreateClient();
        _uow          = factory.UnitOfWork;
        _uow.ClearReceivedCalls();
        _categoryRepo = Substitute.For<ICategoryRepository>();
        _uow.Categories.Returns(_categoryRepo);
    }

    [Fact]
    public async Task GetCategories_ReturnsOkWithList()
    {
        var categories = new List<Category>
        {
            new() { Id = 1, Description = "Politics" },
            new() { Id = 2, Description = "Economy" }
        };
        _categoryRepo.GetNoTrackingAsync().ReturnsForAnyArgs(categories);

        var response = await _client.GetAsync("/api/category");
        var result   = await response.Content.ReadFromJsonAsync<List<CategoryDto>>();

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        result.Should().HaveCount(2);
        result[0].Description.Should().Be("Politics");
        result[1].Description.Should().Be("Economy");
    }

    [Fact]
    public async Task GetCategory_ExistingId_ReturnsOk()
    {
        var category = new Category { Id = 1, Description = "Politics" };
        _categoryRepo.GetByIdAsync(1).ReturnsForAnyArgs(category);

        var response = await _client.GetAsync("/api/category/1");
        var result   = await response.Content.ReadFromJsonAsync<CategoryDto>();

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        result!.Id.Should().Be(1);
        result.Description.Should().Be("Politics");
    }

    [Fact]
    public async Task GetCategory_NonExistingId_Returns404()
    {
        _categoryRepo.GetByIdAsync(99).ReturnsForAnyArgs((Category?)null);

        var response = await _client.GetAsync("/api/category/99");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task PostCategory_ValidDto_ReturnsCreated()
    {
        var dto      = new CategoryDto(0, "Politics");
        var created  = new Category { Id = 1, Description = "Politics" };
        Category? addedEntity = null;

        _categoryRepo.AddAsync(Arg.Any<Category>())
            .Returns(ci =>
            {
                var entity = ci.Arg<Category>();
                addedEntity = entity;
                entity.Id = 1;
                return Task.FromResult<EntityEntry<Category>>(null!);
            });
        _categoryRepo.GetByIdAsync(1).ReturnsForAnyArgs(created);

        var response = await _client.PostAsJsonAsync("/api/category", dto);
        var result   = await response.Content.ReadFromJsonAsync<CategoryDto>();

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        result!.Id.Should().Be(1);
        result.Description.Should().Be("Politics");
        addedEntity.Should().NotBeNull();
        addedEntity!.Description.Should().Be("Politics");
    }

    [Fact]
    public async Task PostCategory_NonZeroId_ReturnsBadRequest()
    {
        var dto = new CategoryDto(5, "Politics");

        var response = await _client.PostAsJsonAsync("/api/category", dto);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task PostCategory_InvalidDescription_ReturnsValidationProblem()
    {
        var dto = new CategoryDto(0, "ab");

        var response = await _client.PostAsJsonAsync("/api/category", dto);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task PutCategory_ValidUpdate_ReturnsNoContent()
    {
        var existing = new Category { Id = 1, Description = "Old" };
        var dto      = new CategoryDto(1, "Politics");
        _categoryRepo.GetByIdAsync(1).ReturnsForAnyArgs(existing);

        var response = await _client.PutAsJsonAsync("/api/category/1", dto);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        existing.Description.Should().Be("Politics");
        await _uow.Received(1).SaveChangesAsync();
    }

    [Fact]
    public async Task PutCategory_IdMismatch_ReturnsBadRequest()
    {
        var dto = new CategoryDto(2, "Politics");

        var response = await _client.PutAsJsonAsync("/api/category/1", dto);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task PutCategory_NotFound_ReturnsBadRequest()
    {
        var dto = new CategoryDto(99, "Politics");
        _categoryRepo.GetByIdAsync(99).ReturnsForAnyArgs((Category?)null);

        var response = await _client.PutAsJsonAsync("/api/category/99", dto);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task PutCategory_InvalidDescription_ReturnsValidationProblem()
    {
        var dto = new CategoryDto(1, "ab");

        var response = await _client.PutAsJsonAsync("/api/category/1", dto);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task DeleteCategory_Existing_ReturnsNoContent()
    {
        var existing = new Category { Id = 1, Description = "Politics" };
        _categoryRepo.GetByIdAsync(1).ReturnsForAnyArgs(existing);

        var response = await _client.DeleteAsync("/api/category/1");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        _categoryRepo.Received(1).Remove(existing);
        await _uow.Received(1).SaveChangesAsync();
    }

    [Fact]
    public async Task DeleteCategory_NotFound_ReturnsBadRequest()
    {
        _categoryRepo.GetByIdAsync(99).ReturnsForAnyArgs((Category?)null);

        var response = await _client.DeleteAsync("/api/category/99");

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}

