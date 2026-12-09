using ConvertEngine.Model;
using ConvertEngine.Strategy;

namespace ConvertTest.Strategy;

[TestClass]
public class AffineStrategyTests
{
    private const double Tolerance = 1e-6;

    private static UnitDefinition Celsius() => new()
    {
        Quantity = Quantity.Temperature,
        Symbol = "°C",
        Name = "Celsius",
        FactorToBase = 1.0,
        OffsetToBase = 273.15,
        Mode = ConversionMode.Affine
    };

    private static UnitDefinition Fahrenheit() => new()
    {
        Quantity = Quantity.Temperature,
        Symbol = "°F",
        Name = "Fahrenheit",
        FactorToBase = 5.0 / 9.0,
        OffsetToBase = 255.3722222222222,
        Mode = ConversionMode.Affine
    };

    [TestMethod]
    public void ToBase_Celsius_AddsZeroPointOffset()
    {
        var strategy = new AffineStrategy();

        Assert.AreEqual(293.15, strategy.ToBase(20, Celsius()), Tolerance);
        Assert.AreEqual(273.15, strategy.ToBase(0, Celsius()), Tolerance);
    }

    [TestMethod]
    public void FromBase_Celsius_SubtractsZeroPointOffset()
    {
        var strategy = new AffineStrategy();

        Assert.AreEqual(20, strategy.FromBase(293.15, Celsius()), Tolerance);
    }

    [TestMethod]
    public void ToBase_Fahrenheit_AppliesFactorAndOffset()
    {
        var strategy = new AffineStrategy();

        Assert.AreEqual(273.15, strategy.ToBase(32, Fahrenheit()), Tolerance);
        Assert.AreEqual(293.15, strategy.ToBase(68, Fahrenheit()), Tolerance);
    }

    [TestMethod]
    public void FromBase_Fahrenheit_InvertsFactorAndOffset()
    {
        var strategy = new AffineStrategy();

        Assert.AreEqual(32, strategy.FromBase(273.15, Fahrenheit()), Tolerance);
    }

    [TestMethod]
    public void RoundTrip_Celsius_BaseAndUnit_AreConsistent()
    {
        var strategy = new AffineStrategy();
        const double original = 20;

        double baseValue = strategy.ToBase(original, Celsius());
        double back = strategy.FromBase(baseValue, Celsius());

        Assert.AreEqual(original, back, Tolerance);
    }
}
