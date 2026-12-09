using ConvertEngine.Model;
using ConvertEngine.Strategy;

namespace ConvertTest.Strategy;

[TestClass]
public class ConversionStrategyFactoryTests
{
    private readonly ConversionStrategyFactory _factory = new();

    [TestMethod]
    public void Resolve_Linear_ReturnsLinearStrategy()
    {
        Assert.IsInstanceOfType(_factory.Resolve(ConversionMode.Linear), typeof(LinearStrategy));
    }

    [TestMethod]
    public void Resolve_Affine_ReturnsAffineStrategy()
    {
        Assert.IsInstanceOfType(_factory.Resolve(ConversionMode.Affine), typeof(AffineStrategy));
    }
}
