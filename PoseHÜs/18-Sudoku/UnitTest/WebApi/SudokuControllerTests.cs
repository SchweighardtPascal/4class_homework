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

public class SudokuControllerTests : IntegrationTest
{
    public SudokuControllerTests(ApiWebApplicationFactory fixture)
        : base(fixture)
    {
    }

    protected IUnitOfWork GetUnitOfWork(bool empty)
    {
        var uow                = Substitute.For<IUnitOfWork>();
        var sudokuRepository   = Substitute.For<ISudokuRepository>();
        var categoryRepository = Substitute.For<ICategoryRepository>();

        var sudokus = new CsvImport<Sudoku>().Read(
            new[]
            {
                "Id;Description;Content;CategoryId",
                "1;Desc1;Content1;1",
                "2;Desc2;Content2;1",
                "3;Desc3;Content3;1",
                "4;Desc4;Content4;1",
            });

        if (!empty)
        {
            sudokuRepository.GetNoTrackingAsync(
                    Arg.Any<Expression<Func<Sudoku, bool>>>(),
                    Arg.Any<Func<IQueryable<Sudoku>, IOrderedQueryable<Sudoku>>>(),
                    Arg.Any<string[]>())
                .Returns(sudokus);

            sudokuRepository.GetByIdAsync(1)
                .Returns(sudokus.Single(s => s.Id == 1));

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

        var response = await client.GetAsync("/sudoku");
        response.EnsureSuccessStatusCode();

        var dtos = await response.Content.ReadAsAsync<IList<SudokuDto>>();

        dtos.Should().HaveCount(4);

        dtos.Single(s => s.Id == 1).Should().BeEquivalentTo(
            new
            {
                Id          = 1,
                Content     = "Content1",
                Description = "Desc1",
                CategoryId  = 1
            });

    }

    [Fact]
    public async Task GetAllEmptyTest()
    {
        var client = GetClient(true);

        var response = await client.GetAsync("/sudoku");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetTest()
    {
        var client = GetClient(false);

        var response = await client.GetAsync("/sudoku/1");
        response.EnsureSuccessStatusCode();

        var dto = await response.Content.ReadAsAsync<SudokuDto>();

        dto.Should().BeEquivalentTo(
            new
            {
                Id          = 1,
                Content     = "Content1",
                Description = "Desc1",
                CategoryId  = 1
            });
    }

    [Fact]
    public async Task GetFailTest()
    {
        var client = GetClient(false);

        var response = await client.GetAsync("/sudoku/232");
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    #endregion
}