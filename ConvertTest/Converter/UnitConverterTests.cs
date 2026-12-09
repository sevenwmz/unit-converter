using ConvertEngine.Provider;
using ConvertEngine.UnitConverter;
using ConvertEngine.Utilities;

namespace ConvertTest.Converter;

[TestClass]
public class UnitConverterTests
{
    private const double Tolerance = 1e-6;

    private static UnitConverter CreateConverter() => new(new HardCodedUnitProvider());

    [TestMethod]
    public void Celsius_To_Fahrenheit_20_ShouldBe_68()
    {
        var converter = CreateConverter();

        Assert.AreEqual(68, converter.Convert(20, "°C", "°F"), Tolerance);
    }

    [TestMethod]
    public void Celsius_To_Kelvin_20_ShouldBe_293_15()
    {
        var converter = CreateConverter();

        Assert.AreEqual(293.15, converter.Convert(20, "°C", "K"), Tolerance);
    }

    [TestMethod]
    public void Fahrenheit_To_Celsius_68_ShouldBe_20()
    {
        var converter = CreateConverter();

        Assert.AreEqual(20, converter.Convert(68, "°F", "°C"), Tolerance);
    }

    [TestMethod]
    public void Kelvin_To_Celsius_273_15_ShouldBe_0()
    {
        var converter = CreateConverter();

        Assert.AreEqual(0, converter.Convert(273.15, "K", "°C"), Tolerance);
    }

    [TestMethod]
    public void FreezingPoint_Anchor_AlignsAcrossScales()
    {
        var converter = CreateConverter();

        Assert.AreEqual(32, converter.Convert(0, "°C", "°F"), Tolerance);
        Assert.AreEqual(273.15, converter.Convert(0, "°C", "K"), Tolerance);
        Assert.AreEqual(0, converter.Convert(32, "°F", "°C"), Tolerance);
    }

    [TestMethod]
    public void BoilingPoint_100C_ShouldBe_212F()
    {
        var converter = CreateConverter();

        Assert.AreEqual(212, converter.Convert(100, "°C", "°F"), Tolerance);
    }

    [TestMethod]
    public void Fahrenheit_Celsius_RoundTrip_ReturnsOriginal()
    {
        var converter = CreateConverter();
        const double original = 98.6;

        double celsius = converter.Convert(original, "°F", "°C");
        double back = converter.Convert(celsius, "°C", "°F");

        Assert.AreEqual(original, back, Tolerance);
    }

    [TestMethod]
    public void Kelvin_Celsius_RoundTrip_ReturnsOriginal()
    {
        var converter = CreateConverter();
        const double original = 300.0;

        double celsius = converter.Convert(original, "K", "°C");
        double back = converter.Convert(celsius, "°C", "K");

        Assert.AreEqual(original, back, Tolerance);
    }

    [TestMethod]
    public void Unknown_Source_Unit_ThrowsUnknownUnit()
    {
        var converter = CreateConverter();

        Assert.ThrowsException<UnknownUnitException>(
            () => converter.Convert(20, "°X", "°C"));
    }

    [TestMethod]
    public void Unknown_Target_Unit_ThrowsUnknownUnit()
    {
        var converter = CreateConverter();

        Assert.ThrowsException<UnknownUnitException>(
            () => converter.Convert(20, "°C", "°X"));
    }
}
