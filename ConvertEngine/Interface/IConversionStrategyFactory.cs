using ConvertEngine.Model;

namespace ConvertEngine.Interface;

/// <summary>Resolves the strategy that matches a unit's conversion mode.</summary>
public interface IConversionStrategyFactory
{
    /// <summary>Return the strategy responsible for the given <paramref name="mode"/>.</summary>
    IConversionStrategy Resolve(ConversionMode mode);
}
