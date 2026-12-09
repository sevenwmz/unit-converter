namespace ConvertEngine.Model;

/// <summary>
/// A first-class unit definition: a named unit tied to one quantity, with the
/// conversion bridge to that quantity's base unit.
/// <para>
/// Base value = source value * <see cref="FactorToBase"/> + <see cref="OffsetToBase"/>.
/// For linear units the offset is 0; for affine scales (temperature) it carries
/// the zero-point offset.
/// </para>
/// </summary>
public sealed class UnitDefinition
{
    /// <summary>The physical quantity this unit belongs to.</summary>
    public Quantity Quantity { get; init; }

    /// <summary>Short symbol, e.g. K, °C, °F, m, kg.</summary>
    public string Symbol { get; init; } = string.Empty;

    /// <summary>Human-readable name, e.g. Celsius, kilogram.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Factor applied to reach the base unit.</summary>
    public double FactorToBase { get; init; }

    /// <summary>Zero-point offset added after the factor (0 for linear units).</summary>
    public double OffsetToBase { get; init; }

    /// <summary>Conversion kind: linear or affine.</summary>
    public ConversionMode Mode { get; init; }
}
