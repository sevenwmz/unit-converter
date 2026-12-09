using ConvertEngine.Interface;
using ConvertEngine.Model;

namespace ConvertEngine.Strategy;

/// <summary>
/// Linear conversion: the base value scales by a factor only, with no offset.
/// </summary>
public sealed class LinearStrategy : IConversionStrategy
{
    public double ToBase(double value, UnitDefinition unit) => value * unit.FactorToBase;

    public double FromBase(double baseValue, UnitDefinition unit) => baseValue / unit.FactorToBase;
}
