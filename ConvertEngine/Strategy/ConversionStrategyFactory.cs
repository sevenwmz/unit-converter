using ConvertEngine.Interface;
using ConvertEngine.Model;

namespace ConvertEngine.Strategy;

/// <summary>
/// Resolves the stateless strategy for a conversion mode. Strategies are
/// singleton-cached because they carry no per-call state.
/// </summary>
public sealed class ConversionStrategyFactory : IConversionStrategyFactory
{
    private static readonly LinearStrategy Linear = new();
    private static readonly AffineStrategy Affine = new();

    public IConversionStrategy Resolve(ConversionMode mode) => mode switch
    {
        ConversionMode.Linear => Linear,
        ConversionMode.Affine => Affine,
        _ => throw new ArgumentOutOfRangeException(
            nameof(mode), mode, $"Unknown conversion mode: {mode}")
    };
}
