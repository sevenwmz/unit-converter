using ConvertEngine.Function;
using ConvertEngine.Interface;
using ConvertEngine.Model;
using ConvertEngine.Strategy;
using ConvertEngine.Utilities;

namespace ConvertEngine.CompoundConverter;

/// <summary>
/// Converts a multi-segment compound expression (e.g. "1 ft 2 in") to a
/// target unit. Each segment is bridged to the base unit and summed, then
/// converted to the target unit.
/// </summary>
public sealed class CompoundUnitConverter
{
    private readonly IUnitDefinitionProvider _provider;
    private readonly IConversionStrategyFactory _strategyFactory;
    private readonly ICompoundExpressionParser _parser;

    public CompoundUnitConverter(IUnitDefinitionProvider provider)
        : this(provider, new ConversionStrategyFactory(), new CompoundExpressionParser())
    {
    }

    public CompoundUnitConverter(
        IUnitDefinitionProvider provider,
        IConversionStrategyFactory strategyFactory,
        ICompoundExpressionParser parser)
    {
        _provider = provider ?? throw new ArgumentNullException(nameof(provider));
        _strategyFactory = strategyFactory ?? throw new ArgumentNullException(nameof(strategyFactory));
        _parser = parser ?? throw new ArgumentNullException(nameof(parser));
    }

    /// <summary>
    /// Convert <paramref name="expression"/> to <paramref name="toSymbol"/>.
    /// </summary>
    /// <exception cref="InvalidUnitExpressionException">The expression is malformed.</exception>
    /// <exception cref="UnknownUnitException">The target or a segment unit is unknown.</exception>
    /// <exception cref="IncompatibleUnitsException">Segments or the target differ in quantity.</exception>
    public double Convert(string expression, string toSymbol)
    {
        var definitions = _provider.GetDefinitions();
        var segments = _parser.Parse(expression, definitions);

        if (!definitions.TryGetValue(toSymbol, out var to))
            throw new UnknownUnitException(toSymbol);

        // The target unit is the reference: every segment must share its
        // quantity. If any segment differs, the conversion cannot proceed.
        var mismatched = segments.FirstOrDefault(s => s.Unit.Quantity != to.Quantity);
        if (mismatched is not null)
            throw new IncompatibleUnitsException(mismatched.Unit.Name, to.Name);

        double baseValue = 0;
        foreach (var segment in segments)
        {
            var strategy = _strategyFactory.Resolve(segment.Unit.Mode);
            baseValue += strategy.ToBase(segment.Value, segment.Unit);
        }

        var toStrategy = _strategyFactory.Resolve(to.Mode);
        return toStrategy.FromBase(baseValue, to);
    }
}
