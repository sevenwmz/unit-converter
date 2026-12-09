using ConvertEngine.Interface;
using ConvertEngine.Model;

namespace ConvertEngine.Strategy;

/// <summary>
/// Affine conversion: base = value * factor + offset. Used by temperature scales.
/// </summary>
public sealed class AffineStrategy : IConversionStrategy
{
    public double ToBase(double value, UnitDefinition unit)
        => value * unit.FactorToBase + unit.OffsetToBase;

    public double FromBase(double baseValue, UnitDefinition unit)
        => (baseValue - unit.OffsetToBase) / unit.FactorToBase;
}
