using ConvertEngine.Interface;
using ConvertEngine.Strategy;
using ConvertEngine.Utilities;

namespace ConvertEngine.UnitConverter;

/// <summary>
/// Converts a single value between two units of the same quantity, bridging
/// through the quantity's base unit via the resolved strategy.
/// </summary>
public sealed class UnitConverter
{
    private readonly IUnitDefinitionProvider _provider;
    private readonly IConversionStrategyFactory _strategyFactory;

    public UnitConverter(IUnitDefinitionProvider provider)
        : this(provider, new ConversionStrategyFactory())
    {
    }

    public UnitConverter(IUnitDefinitionProvider provider, IConversionStrategyFactory strategyFactory)
    {
        _provider = provider ?? throw new ArgumentNullException(nameof(provider));
        _strategyFactory = strategyFactory ?? throw new ArgumentNullException(nameof(strategyFactory));
    }

    /// <summary>
    /// Convert <paramref name="value"/> from <paramref name="fromSymbol"/> to
    /// <paramref name="toSymbol"/>.
    /// </summary>
    /// <exception cref="UnknownUnitException">A symbol is missing from the definitions.</exception>
    /// <exception cref="IncompatibleUnitsException">The two units belong to different quantities.</exception>
    public double Convert(double value, string fromSymbol, string toSymbol)
    {
        var definitions = _provider.GetDefinitions();
        if (!definitions.TryGetValue(fromSymbol, out var from))
            throw new UnknownUnitException(fromSymbol);
        if (!definitions.TryGetValue(toSymbol, out var to))
            throw new UnknownUnitException(toSymbol);
        if (from.Quantity != to.Quantity)
            throw new IncompatibleUnitsException(from.Name, to.Name);

        var fromStrategy = _strategyFactory.Resolve(from.Mode);
        var toStrategy = _strategyFactory.Resolve(to.Mode);

        double baseValue = fromStrategy.ToBase(value, from);
        return toStrategy.FromBase(baseValue, to);
    }
}
