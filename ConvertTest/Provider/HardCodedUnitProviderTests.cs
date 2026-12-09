using ConvertEngine.Model;
using ConvertEngine.Provider;

namespace ConvertTest.Provider;

[TestClass]
public class HardCodedUnitProviderTests
{
    private const double Tolerance = 1e-6;
    private readonly HardCodedUnitProvider _provider = new();

    [TestMethod]
    public void GetDefinitions_ContainsAllQuantities()
    {
        var definitions = _provider.GetDefinitions();

        Assert.AreEqual(17, definitions.Count);
        Assert.AreEqual(3, definitions.Values.Count(u => u.Quantity == Quantity.Temperature));
        Assert.AreEqual(5, definitions.Values.Count(u => u.Quantity == Quantity.Length));
        Assert.AreEqual(3, definitions.Values.Count(u => u.Quantity == Quantity.Mass));
        Assert.AreEqual(6, definitions.Values.Count(u => u.Quantity == Quantity.Pressure));
    }

    [TestMethod]
    public void GetDefinitions_KnownUnit_HasExpectedFactorOffsetAndMode()
    {
        var definitions = _provider.GetDefinitions();

        Assert.AreEqual(1.0, definitions["°C"].FactorToBase, Tolerance);
        Assert.AreEqual(273.15, definitions["°C"].OffsetToBase, Tolerance);
        Assert.AreEqual(ConversionMode.Affine, definitions["°C"].Mode);

        Assert.AreEqual(5.0 / 9.0, definitions["°F"].FactorToBase, Tolerance);
        Assert.AreEqual(ConversionMode.Affine, definitions["°F"].Mode);

        Assert.AreEqual(0.0254, definitions["in"].FactorToBase, Tolerance);
        Assert.AreEqual(0.45359237, definitions["lb"].FactorToBase, Tolerance);
        Assert.AreEqual(101325.0 / 760.0, definitions["Torr"].FactorToBase, Tolerance);
        Assert.AreEqual(6894.757293168, definitions["psi"].FactorToBase, Tolerance);
        Assert.AreEqual(100.0, definitions["mbar"].FactorToBase, Tolerance);
    }

    [TestMethod]
    public void GetDefinitions_SymbolLookup_IsCaseInsensitive()
    {
        var definitions = _provider.GetDefinitions();

        Assert.IsTrue(definitions.ContainsKey("cm"));
        Assert.IsTrue(definitions.ContainsKey("CM"));
        Assert.AreSame(definitions["cm"], definitions["CM"]);
    }

    [TestMethod]
    public void GetDefinitions_UnknownSymbol_IsAbsent()
    {
        Assert.IsFalse(_provider.GetDefinitions().ContainsKey("xyz"));
    }
}
