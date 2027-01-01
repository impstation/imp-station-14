using System;
using Content.Shared._Impstation.Supermatter;
using Content.Shared.Atmos;
using NUnit.Framework;

namespace Content.Tests.Shared._Impstation.Supermatter;

[TestFixture, TestOf(typeof(SupermatterConstants))]
[Parallelizable(ParallelScope.All)]
public sealed class SupermatterGasDataTest
{
    /// <summary>
    /// Assert that the supermatter has data for all gases.
    /// </summary>
    [Test]
    public void TestEnumerate()
    {
        var gasData = SupermatterConstants.GasData.Keys;

        Assert.That(gasData, Is.EquivalentTo(Enum.GetValues<Gas>()));
    }
}
