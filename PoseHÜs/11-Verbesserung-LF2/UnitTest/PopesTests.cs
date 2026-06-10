/*--------------------------------------------------------------
 *				HTBLA-Leonding / Class: 4xHIF
 *--------------------------------------------------------------
 *              Musterlösung-HA
 *--------------------------------------------------------------
 * Description: Popes UnitTests
 *--------------------------------------------------------------
 */

using System.Linq;
using FluentAssertions;
using Popes;
using Xunit;

namespace UnitTest;

public class PopesTests
{
    [Fact]
    public void Task1Test()
    {
        var popes = Task1.ReadPopesFromFile("Data/PopeListFromChatGPT.txt").ToList();
        popes.Should().HaveCount(267);

        popes = popes.OrderBy(p => p.From).ThenBy(p => p.To).ToList();

        popes[0].Should().BeEquivalentTo(new
        {
            Name = "Peter",
            From = 30,
            IsHoly = true
        });

        popes[^4].Should().BeEquivalentTo(new
        {
            Name = "John Paul",
            NameCount = "II",
            From = 1978,
            To = 2005,
            IsHoly = true
        });

        popes[^2].Should().BeEquivalentTo(new
        {
            Name = "Francis",
            NameCount = string.Empty,
            From = 2013,
            To = 2025,
            IsHoly = false
        });

        popes[^1].Should().BeEquivalentTo(new
        {
            Name = "Leo",
            NameCount = "XIV",
            From = 2025,
            To = (int?)null,
            IsHoly = false
        });
    }

    [Fact]
    public void Task2Test()
    {
        var popes = Task1.ReadPopesFromFile("Data/PopeListFromChatGPT.txt").ToList();
        popes.Should().HaveCount(267);
        var names = popes.Task2_GetNames().ToList();

        names.Should().HaveCount(82);

        names.First().Should().BeEquivalentTo(
            new
            {
                First = 140,
                Last = 1958,
                Name = "Pius"
            });
        names.First().Popes.Should().HaveCount(12);
        names.First().Popes.Should().OnlyContain(p => p.Name == "Pius");

        names.Last().Should().BeEquivalentTo(
            new
            {
                First = 827,
                Last = 827,
                Name = "Valentine"
            });
        names.Last().Popes.Should().HaveCount(1);
        names.Last().Popes.Should().OnlyContain(p => p.Name == "Valentine");
    }

    [Fact]
    public void Task3Test()
    {
        var popes = Task1.ReadPopesFromFile(@"Data\PopeListFromChatGPT.txt").ToList();
        popes.Should().HaveCount(267);
        var centuries = popes.Task3_GetCenturies().ToList();

        centuries.Should().HaveCount(21);
        centuries.First().Should().BeOfType(new PopeCentury().GetType());

        centuries.First().Should().BeEquivalentTo(
            new
            {
                From = 0
            });
        centuries.First().Popes.Should().HaveCount(5);
        centuries.First().Popes[0].Should().BeOfType(new Pope().GetType());

        centuries.Last().Should().BeEquivalentTo(
            new
            {
                From = 2000
            });
        centuries.Last().Popes.Should().HaveCount(3);
        var popesIn2000 = new[] { "Benedict", "Francis", "Leo" };
        centuries.Last().Popes.Should().OnlyContain(p => popesIn2000.Contains(p.Name));
    }

    [Fact]
    public void Task4Test()
    {
        var popes = Task1.ReadPopesFromFile("Data/PopeListFromChatGPT.txt").ToList();
        popes.Should().HaveCount(267);
        var centuries = popes.Task4_GetCenturies().ToList();

        centuries.Should().HaveCount(21);

        centuries.Should().BeInAscendingOrder(c => c.From);
        centuries.First().Should().BeEquivalentTo(
            new
            {
                From = 0
            });

        centuries.First().PopeNames.Should().HaveCount(5);
        centuries.First().PopeNames[0].Should().BeOfType("".GetType());
        centuries.First().PopeNames.Should().BeEquivalentTo("Peter", "Linus", "Anacletus", "Clement", "Evaristus");
        centuries.First().Info.Should().Contain("Leben und Tod von");

        centuries.Last().Should().BeEquivalentTo(
            new
            {
                From = 2000
            });
        centuries.Last().PopeNames.Should().HaveCount(3);
        centuries.Last().PopeNames.Should().BeEquivalentTo("Benedict", "Francis", "Leo");
        centuries.Last().Info.Should().Contain("künstliche Intelligenz");
    }
}