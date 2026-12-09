using ConvertEngine.Model;

namespace ConvertEngine.Interface;

/// <summary>
/// Converts between a unit and its quantity's base unit. A strategy is chosen
/// by <see cref="ConversionMode"/> so linear scaling and affine offsets are
/// handled by separate implementations.
/// </summary>
public interface IConversionStrategy
{
    /// <summary>Convert a value from the given unit to the base unit.</summary>
    double ToBase(double value, UnitDefinition unit);

    /// <summary>Convert a base-unit value back to the given unit.</summary>
    double FromBase(double baseValue, UnitDefinition unit);
}
