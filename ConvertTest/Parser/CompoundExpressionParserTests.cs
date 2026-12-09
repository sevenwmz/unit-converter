using ConvertEngine.Function;
using ConvertEngine.Model;
using ConvertEngine.Utilities;

namespace ConvertTest.Parser;

[TestClass]
public class CompoundExpressionParserTests
{
    private const double Tolerance = 1e-6;
    private readonly CompoundExpressionParser _parser = new();

    private static IReadOnlyDictionary<string, UnitDefinition> Definitions()
    {
        UnitDefinition Def(Quantity quantity, string symbol, string name, double factor, double offset, ConversionMode mode) => new()
        {
            Quantity = quantity,
            Symbol = symbol,
            Name = name,
            FactorToBase = factor,
            OffsetToBase = offset,
            Mode = mode
        };

        return new Dictionary<string, UnitDefinition>
        {
            ["m"] = Def(Quantity.Length, "m", "Metre", 1.0, 0.0, ConversionMode.Linear),
            ["cm"] = Def(Quantity.Length, "cm", "Centimetre", 0.01, 0.0, ConversionMode.Linear),
            ["in"] = Def(Quantity.Length, "in", "Inch", 0.0254, 0.0, ConversionMode.Linear),
            ["ft"] = Def(Quantity.Length, "ft", "Foot", 0.3048, 0.0, ConversionMode.Linear),
            ["°C"] = Def(Quantity.Temperature, "°C", "Celsius", 1.0, 273.15, ConversionMode.Affine)
        };
    }

    [TestMethod]
    public void Parse_SingleSegment_PairsValueWithUnit()
    {
        var segments = _parser.Parse("14 in", Definitions());

        Assert.AreEqual(1, segments.Count);
        Assert.AreEqual(14, segments[0].Value, Tolerance);
        Assert.AreEqual("in", segments[0].Unit.Symbol);
    }

    [TestMethod]
    public void Parse_MultipleSegments_PairsEachValueWithUnit()
    {
        var segments = _parser.Parse("1 ft 2 in", Definitions());

        Assert.AreEqual(2, segments.Count);
        Assert.AreEqual(1, segments[0].Value, Tolerance);
        Assert.AreEqual("ft", segments[0].Unit.Symbol);
        Assert.AreEqual(2, segments[1].Value, Tolerance);
        Assert.AreEqual("in", segments[1].Unit.Symbol);
    }

    [TestMethod]
    public void Parse_WhitespaceVariants_SplitsIntoSameSegments()
    {
        var segments = _parser.Parse("10\u00A0ft\u30002\tin", Definitions());

        Assert.AreEqual(2, segments.Count);
        Assert.AreEqual(10, segments[0].Value, Tolerance);
        Assert.AreEqual("ft", segments[0].Unit.Symbol);
        Assert.AreEqual(2, segments[1].Value, Tolerance);
        Assert.AreEqual("in", segments[1].Unit.Symbol);
    }

    [TestMethod]
    public void Parse_EmptyExpression_ThrowsInvalidExpression()
    {
        Assert.ThrowsException<InvalidUnitExpressionException>(
            () => _parser.Parse("   ", Definitions()));
    }

    [TestMethod]
    public void Parse_OddTokenCount_ThrowsInvalidExpression()
    {
        Assert.ThrowsException<InvalidUnitExpressionException>(
            () => _parser.Parse("1 ft 2", Definitions()));
    }

    [TestMethod]
    public void Parse_NonNumericValue_ThrowsInvalidExpression()
    {
        Assert.ThrowsException<InvalidUnitExpressionException>(
            () => _parser.Parse("abc in", Definitions()));
    }

    [TestMethod]
    public void Parse_UnknownUnit_ThrowsUnknownUnit()
    {
        var exception = Assert.ThrowsException<UnknownUnitException>(
            () => _parser.Parse("1 xyz", Definitions()));

        Assert.AreEqual("xyz", exception.Symbol);
    }
}
