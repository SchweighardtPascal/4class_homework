/*--------------------------------------------------------------
 *				HTBLA-Leonding / Class: 1xHIF
 *--------------------------------------------------------------
 *              Musterlösung
 *--------------------------------------------------------------
 * Description: Robot UnitTest
 *--------------------------------------------------------------
 */

using System;
using System.Linq;
using System.Threading.Tasks;

using Core.Entities;

using FluentAssertions;

using UnitTest.Repository.Fixtures;
using Xunit;

namespace UnitTest.Repository;

[Collection(nameof(MyRepositoryTests))]
public sealed class SudokuRepositoryTests : RepositoryTest
{
    #region crt and overrides

    public SudokuRepositoryTests(RepositoryTestFixture testFixture) : base(testFixture)
    {
    }

    #endregion

    [Fact]
    public async Task CheckMappingTest()
    {
        var uow = GetUnitOfWork();

        var all = await uow.SudokuRepository.GetAsync((l) => l.Category.Description == "My", null, nameof(Sudoku.Category));

        all.Should().HaveCount(1);

        var my = all.Single();

        // Check Mapping!

        my.Should().BeEquivalentTo(
            new
            {
                Content = "1",
                Description  = "MyFirst",
                LastStored = new DateTime(2024,2,29,13,35,0)
            });
    }
}