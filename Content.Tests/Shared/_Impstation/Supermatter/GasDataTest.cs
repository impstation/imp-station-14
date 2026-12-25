using Content.Shared._Impstation.Supermatter;
using Content.Shared.Atmos;
using NUnit.Framework;

namespace Content.Tests.Shared._Impstation.Supermatter;

[TestFixture, TestOf(typeof(SupermatterConstants))]
[Parallelizable(ParallelScope.All)]
public sealed class GasDataTest
{
    /// <summary>
    /// Assert that the supermatter has data for all gases.
    /// </summary>
    [Test]
    public void TestEnumerate()
    {
        var gasData = SupermatterConstants.GasData.Keys;

        var expectedList = new Gas[Atmospherics.TotalNumberOfGases];
        for (var i = 0; i < Atmospherics.TotalNumberOfGases; i++)
        {
            expectedList[i] = (Gas)i;
        }

        Assert.That(gasData, Is.EquivalentTo(expectedList));
    }
}
