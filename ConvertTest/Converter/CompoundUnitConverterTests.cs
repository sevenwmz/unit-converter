using ConvertEngine.CompoundConverter;
using ConvertEngine.Provider;
using ConvertEngine.Utilities;

namespace ConvertTest.Converter;

[TestClass]
public class CompoundUnitConverterTests
{
    private const double Tolerance = 1e-6;

    private static CompoundUnitConverter CreateConverter() =>
        new(new HardCodedUnitProvider());

    // ---------- Length (base unit m) ----------

    [TestMethod]
    public void Length_Meter_To_Inch_10_ShouldBe_393_700787()
    {
        var converter = CreateConverter();

        Assert.AreEqual(393.700787, converter.Convert("10 m", "in"), Tolerance);
    }

    [TestMethod]
    public void Length_Foot_To_Inch_1_ShouldBe_12()
    {
        var converter = CreateConverter();

        Assert.AreEqual(12, converter.Convert("1 ft", "in"), Tolerance);
    }

    [TestMethod]
    public void Length_Inch_To_Cm_1_ShouldBe_2_54()
    {
        var converter = CreateConverter();

        Assert.AreEqual(2.54, converter.Convert("1 in", "cm"), Tolerance);
    }

    [TestMethod]
    public void Compound_1ft_2in_To_Inch_ShouldBe_14()
    {
        var converter = CreateConverter();

        Assert.AreEqual(14, converter.Convert("1 ft 2 in", "in"), Tolerance);
    }

    [TestMethod]
    public void Compound_1ft_2in_To_Meter_ShouldBe_0_3556()
    {
        var converter = CreateConverter();

        Assert.AreEqual(0.3556, converter.Convert("1 ft 2 in", "m"), Tolerance);
    }

    [TestMethod]
    public void Compound_1ft_2in_To_Cm_ShouldBe_35_56()
    {
        var converter = CreateConverter();

        Assert.AreEqual(35.56, converter.Convert("1 ft 2 in", "cm"), Tolerance);
    }

    [TestMethod]
    public void Compound_10ft_2in_To_Meter_ShouldBe_3_0988()
    {
        var converter = CreateConverter();

        Assert.AreEqual(3.0988, converter.Convert("10 ft 2 in", "m"), Tolerance);
    }

    [TestMethod]
    public void Length_Meter_To_Meter_ShouldBe_Self()
    {
        var converter = CreateConverter();

        Assert.AreEqual(3.0, converter.Convert("3 m", "m"), Tolerance);
    }

    [TestMethod]
    public void Length_Inch_To_Cm_2_5_ShouldBe_6_35()
    {
        var converter = CreateConverter();

        Assert.AreEqual(6.35, converter.Convert("2.5 in", "cm"), Tolerance);
    }

    [TestMethod]
    public void Length_Meter_Foot_RoundTrip_ReturnsOriginal()
    {
        var converter = CreateConverter();
        const double original = 4.0;

        double ft = converter.Convert($"{original} m", "ft");
        double back = converter.Convert($"{ft} ft", "m");

        Assert.AreEqual(original, back, Tolerance);
    }

    [TestMethod]
    public void Compound_FullWidthAndTabSpaces_ShouldParse()
    {
        var converter = CreateConverter();
        string expression = "1\u3000ft\t2\u3000in";

        Assert.AreEqual(14, converter.Convert(expression, "in"), Tolerance);
    }

    // ---------- Mass (base unit kg) ----------

    [TestMethod]
    public void Mass_Kilogram_To_Gram_1_ShouldBe_1000()
    {
        var converter = CreateConverter();

        Assert.AreEqual(1000, converter.Convert("1 kg", "g"), Tolerance);
    }

    [TestMethod]
    public void Mass_Pound_To_Kilogram_1_ShouldBe_0_45359237()
    {
        var converter = CreateConverter();

        Assert.AreEqual(0.45359237, converter.Convert("1 lb", "kg"), Tolerance);
    }

    [TestMethod]
    public void Mass_Kilogram_To_Pound_1_ShouldBe_2_20462262()
    {
        var converter = CreateConverter();

        Assert.AreEqual(2.20462262, converter.Convert("1 kg", "lb"), Tolerance);
    }

    [TestMethod]
    public void Mass_Pound_To_Gram_1_ShouldBe_453_59237()
    {
        var converter = CreateConverter();

        Assert.AreEqual(453.59237, converter.Convert("1 lb", "g"), Tolerance);
    }

    [TestMethod]
    public void Mass_Pound_To_Gram_2_5_ShouldBe_1133_980925()
    {
        var converter = CreateConverter();

        Assert.AreEqual(1133.980925, converter.Convert("2.5 lb", "g"), Tolerance);
    }

    [TestMethod]
    public void Mass_Zero_Kilogram_To_Gram_ShouldBe_Zero()
    {
        var converter = CreateConverter();

        Assert.AreEqual(0.0, converter.Convert("0 kg", "g"), Tolerance);
    }

    [TestMethod]
    public void Mass_Kilogram_Pound_RoundTrip_ReturnsOriginal()
    {
        var converter = CreateConverter();
        const double original = 5.0;

        double lb = converter.Convert($"{original} kg", "lb");
        double back = converter.Convert($"{lb} lb", "kg");

        Assert.AreEqual(original, back, Tolerance);
    }

    // ---------- Pressure (base unit Pa) ----------

    [TestMethod]
    public void Pressure_Bar_To_Pascal_1_ShouldBe_100000()
    {
        var converter = CreateConverter();

        Assert.AreEqual(100000, converter.Convert("1 bar", "Pa"), Tolerance);
    }

    [TestMethod]
    public void Pressure_Atmosphere_To_Pascal_1_ShouldBe_101325()
    {
        var converter = CreateConverter();

        Assert.AreEqual(101325, converter.Convert("1 atm", "Pa"), Tolerance);
    }

    [TestMethod]
    public void Pressure_Millibar_To_Pascal_1_ShouldBe_100()
    {
        var converter = CreateConverter();

        Assert.AreEqual(100, converter.Convert("1 mbar", "Pa"), Tolerance);
    }

    [TestMethod]
    public void Pressure_Pascal_To_Millibar_1_ShouldBe_0_01()
    {
        var converter = CreateConverter();

        Assert.AreEqual(0.01, converter.Convert("1 Pa", "mbar"), Tolerance);
    }

    [TestMethod]
    public void Pressure_Psi_To_Pascal_1_ShouldBe_6894_757293168()
    {
        var converter = CreateConverter();

        Assert.AreEqual(6894.757293168, converter.Convert("1 psi", "Pa"), Tolerance);
    }

    [TestMethod]
    public void Pressure_Torr_To_Pascal_1_ShouldBe_133_3223684()
    {
        var converter = CreateConverter();

        Assert.AreEqual(133.3223684, converter.Convert("1 Torr", "Pa"), Tolerance);
    }

    [TestMethod]
    public void Pressure_Bar_To_Pascal_1_5_ShouldBe_150000()
    {
        var converter = CreateConverter();

        Assert.AreEqual(150000.0, converter.Convert("1.5 bar", "Pa"), Tolerance);
    }

    [TestMethod]
    public void Pressure_Bar_Atmosphere_RoundTrip_ReturnsOriginal()
    {
        var converter = CreateConverter();
        const double original = 2.0;

        double atm = converter.Convert($"{original} bar", "atm");
        double back = converter.Convert($"{atm} atm", "bar");

        Assert.AreEqual(original, back, Tolerance);
    }

    [TestMethod]
    public void Pressure_Torr_Bar_RoundTrip_ReturnsOriginal()
    {
        var converter = CreateConverter();
        const double original = 760.0;

        double bar = converter.Convert($"{original} Torr", "bar");
        double back = converter.Convert($"{bar} bar", "Torr");

        Assert.AreEqual(original, back, Tolerance);
    }

    // ---------- Errors ----------

    [TestMethod]
    public void Unknown_Source_Unit_ThrowsUnknownUnit()
    {
        var converter = CreateConverter();

        Assert.ThrowsException<UnknownUnitException>(
            () => converter.Convert("1 xx", "in"));
    }

    [TestMethod]
    public void Incompatible_Quantity_ThrowsIncompatibleUnits()
    {
        var converter = CreateConverter();

        Assert.ThrowsException<IncompatibleUnitsException>(
            () => converter.Convert("1 m", "°C"));
    }

    [TestMethod]
    public void Invalid_Expression_ThrowsInvalidExpression()
    {
        var converter = CreateConverter();

        Assert.ThrowsException<InvalidUnitExpressionException>(
            () => converter.Convert("abc in", "cm"));
    }

    [TestMethod]
    public void Compound_MixedQuantity_ThrowsIncompatibleUnits()
    {
        var converter = CreateConverter();

        Assert.ThrowsException<IncompatibleUnitsException>(
            () => converter.Convert("1 ft 2 °C", "m"));
    }

    [TestMethod]
    public void Compound_OddTokenCount_ThrowsInvalidExpression()
    {
        var converter = CreateConverter();

        Assert.ThrowsException<InvalidUnitExpressionException>(
            () => converter.Convert("1 ft in", "in"));
    }

    [TestMethod]
    public void Compound_UnknownUnit_ThrowsUnknownUnit()
    {
        var converter = CreateConverter();

        Assert.ThrowsException<UnknownUnitException>(
            () => converter.Convert("1 xx 2 in", "m"));
    }

    [TestMethod]
    public void Compound_TargetUnknownUnit_ThrowsUnknownUnit()
    {
        var converter = CreateConverter();

        Assert.ThrowsException<UnknownUnitException>(
            () => converter.Convert("1 ft 2 in", "xx"));
    }
}
