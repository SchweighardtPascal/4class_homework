namespace UnitTest.WebApi;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Net;
using System.Net.Http;
using System.Reflection.PortableExecutable;
using System.Threading.Tasks;

using Base.Tools.CsvImport;

using Core.Contracts;
using Core.DataTransferObjects;
using Core.Entities;

using FluentAssertions;

using Microsoft.Extensions.DependencyInjection;

using NSubstitute;

using Persistence;
using Persistence.Repositories;

using UnitTest.WebApi.Fixtures;
using UnitTest.WebApi.Utils;

using Xunit;

public class CategoryControllerTests : IntegrationTest
{
    public CategoryControllerTests(ApiWebApplicationFactory fixture)
        : base(fixture)
    {
    }

    protected IUnitOfWork GetUnitOfWork(bool empty)
    {
        var uow                = Substitute.For<IUnitOfWork>();
        var sudokuRepository   = Substitute.For<ISudokuRepository>();
        var categoryRepository = Substitute.For<ICategoryRepository>();

        var categories = new CsvImport<Category>().Read(
            new[]
            {
                "Id;Description",
                "1;Desc1",
                "2;Desc2",
                "3;Desc3",
                "4;Desc4",
            });

        if (!empty)
        {
            categoryRepository.GetNoTrackingAsync(
                    Arg.Any<Expression<Func<Category, bool>>>(),
                    Arg.Any<Func<IQueryable<Category>, IOrderedQueryable<Category>>>(),
                    Arg.Any<string[]>())
                .Returns(categories);

            categoryRepository.GetByIdAsync(1)
                .Returns(categories.Single(s => s.Id == 1));

            uow.SudokuRepository.Returns(sudokuRepository);
            uow.CategoryRepository.Returns(categoryRepository);
        }

        return uow;
    }

    #region get

    protected HttpClient GetClient(bool empty)
    {
        return _factory
            .WithWebHostBuilder(builder => { builder.ConfigureServices(services => { services.AddSingleton<IUnitOfWork>(GetUnitOfWork(empty)); }); })
            .CreateClient();

    }

    [Fact]
    public async Task GetAllTest()
    {
        var client = GetClient(false);

        var response = await client.GetAsync("/category");
        response.EnsureSuccessStatusCode();

        var dtos = await response.Content.ReadAsAsync<IList<SudokuDto>>();

        dtos.Should().HaveCount(4);

        dtos.Single(s => s.Id == 1).Should().BeEquivalentTo(
            new
            {
                Id          = 1,
                Description = "Desc1",
            });
    }

    [Fact]
    public async Task GetAllEmptyTest()
    {
        var client = GetClient(true);

        var response = await client.GetAsync("/category");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetTest()
    {
        var client = GetClient(false);

        var response = await client.GetAsync("/category/1");
        response.EnsureSuccessStatusCode();

        var dto = await response.Content.ReadAsAsync<SudokuDto>();

        dto.Should().BeEquivalentTo(
            new
            {
                Id          = 1,
                Description = "Desc1",
            });
    }

    [Fact]
    public async Task GetFailTest()
    {
        var client = GetClient(false);

        var response = await client.GetAsync("/category/232");
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    #endregion
}