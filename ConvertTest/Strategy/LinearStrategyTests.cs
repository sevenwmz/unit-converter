using ConvertEngine.Model;
using ConvertEngine.Strategy;

namespace ConvertTest.Strategy;

[TestClass]
public class LinearStrategyTests
{
    private const double Tolerance = 1e-6;

    private static UnitDefinition Cm() => new()
    {
        Quantity = Quantity.Length,
        Symbol = "cm",
        Name = "Centimetre",
        FactorToBase = 0.01,
        OffsetToBase = 0.0,
        Mode = ConversionMode.Linear
    };

    [TestMethod]
    public void ToBase_ConvertsUnitToBase_UsingFactor()
    {
        var strategy = new LinearStrategy();

        double baseValue = strategy.ToBase(150, Cm());

        Assert.AreEqual(1.5, baseValue, Tolerance);
    }

    [TestMethod]
    public void FromBase_ConvertsBaseBackToUnit_ByDividingFactor()
    {
        var strategy = new LinearStrategy();

        double unitValue = strategy.FromBase(1.5, Cm());

        Assert.AreEqual(150, unitValue, Tolerance);
    }

    [TestMethod]
    public void RoundTrip_BaseAndUnit_AreConsistent()
    {
        var strategy = new LinearStrategy();
        const double original = 250;

        double baseValue = strategy.ToBase(original, Cm());
        double back = strategy.FromBase(baseValue, Cm());

        Assert.AreEqual(original, back, Tolerance);
    }
}
