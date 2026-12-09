using ConvertEngine.Interface;
using ConvertEngine.Model;

namespace ConvertEngine.Provider;

/// <summary>
/// Hard-coded definitions, grouped by quantity. Each group returns its own
/// dictionary; the groups are concatenated into one lookup at startup.
/// Adding a new quantity means adding one group method and concatenating it.
/// </summary>
public sealed class HardCodedUnitProvider : IUnitDefinitionProvider
{
    public IReadOnlyDictionary<string, UnitDefinition> GetDefinitions()
    {
        var all = TemperatureUnits()
            .Concat(LengthUnits())
            .Concat(MassUnits())
            .Concat(PressureUnits())
            .ToDictionary(
                kv => kv.Key,
                kv => kv.Value,
                StringComparer.OrdinalIgnoreCase);

        Validate(all);
        return all;
    }

    // Temperature (affine, base unit K).
    private static Dictionary<string, UnitDefinition> TemperatureUnits() => new(StringComparer.OrdinalIgnoreCase)
    {
        ["K"] = new UnitDefinition
        {
            Quantity = Quantity.Temperature,
            Symbol = "K",
            Name = "Kelvin",
            FactorToBase = 1.0,
            OffsetToBase = 0.0,
            Mode = ConversionMode.Affine
        },
        ["°C"] = new UnitDefinition
        {
            Quantity = Quantity.Temperature,
            Symbol = "°C",
            Name = "Celsius",
            FactorToBase = 1.0,
            OffsetToBase = 273.15,
            Mode = ConversionMode.Affine
        },
        ["°F"] = new UnitDefinition
        {
            Quantity = Quantity.Temperature,
            Symbol = "°F",
            Name = "Fahrenheit",
            FactorToBase = 5.0 / 9.0,
            OffsetToBase = 273.15 - 32.0 * 5.0 / 9.0,
            Mode = ConversionMode.Affine
        }
    };

    // Length (linear, base unit m).
    private static Dictionary<string, UnitDefinition> LengthUnits() => new(StringComparer.OrdinalIgnoreCase)
    {
        ["m"] = new UnitDefinition
        {
            Quantity = Quantity.Length,
            Symbol = "m",
            Name = "Metre",
            FactorToBase = 1.0,
            OffsetToBase = 0.0,
            Mode = ConversionMode.Linear
        },
        ["cm"] = new UnitDefinition
        {
            Quantity = Quantity.Length,
            Symbol = "cm",
            Name = "Centimetre",
            FactorToBase = 0.01,
            OffsetToBase = 0.0,
            Mode = ConversionMode.Linear
        },
        ["mm"] = new UnitDefinition
        {
            Quantity = Quantity.Length,
            Symbol = "mm",
            Name = "Millimetre",
            FactorToBase = 0.001,
            OffsetToBase = 0.0,
            Mode = ConversionMode.Linear
        },
        ["in"] = new UnitDefinition
        {
            Quantity = Quantity.Length,
            Symbol = "in",
            Name = "Inch",
            FactorToBase = 0.0254,
            OffsetToBase = 0.0,
            Mode = ConversionMode.Linear
        },
        ["ft"] = new UnitDefinition
        {
            Quantity = Quantity.Length,
            Symbol = "ft",
            Name = "Foot",
            FactorToBase = 0.3048,
            OffsetToBase = 0.0,
            Mode = ConversionMode.Linear
        }
    };

    // Mass (linear, base unit kg).
    private static Dictionary<string, UnitDefinition> MassUnits() => new(StringComparer.OrdinalIgnoreCase)
    {
        ["kg"] = new UnitDefinition
        {
            Quantity = Quantity.Mass,
            Symbol = "kg",
            Name = "Kilogram",
            FactorToBase = 1.0,
            OffsetToBase = 0.0,
            Mode = ConversionMode.Linear
        },
        ["g"] = new UnitDefinition
        {
            Quantity = Quantity.Mass,
            Symbol = "g",
            Name = "Gram",
            FactorToBase = 0.001,
            OffsetToBase = 0.0,
            Mode = ConversionMode.Linear
        },
        ["lb"] = new UnitDefinition
        {
            Quantity = Quantity.Mass,
            Symbol = "lb",
            Name = "Pound",
            FactorToBase = 0.45359237,
            OffsetToBase = 0.0,
            Mode = ConversionMode.Linear
        }
    };

    // Pressure (linear, base unit Pa).
    private static Dictionary<string, UnitDefinition> PressureUnits() => new(StringComparer.OrdinalIgnoreCase)
    {
        ["Pa"] = new UnitDefinition
        {
            Quantity = Quantity.Pressure,
            Symbol = "Pa",
            Name = "Pascal",
            FactorToBase = 1.0,
            OffsetToBase = 0.0,
            Mode = ConversionMode.Linear
        },
        ["mbar"] = new UnitDefinition
        {
            Quantity = Quantity.Pressure,
            Symbol = "mbar",
            Name = "Millibar",
            FactorToBase = 100.0,
            OffsetToBase = 0.0,
            Mode = ConversionMode.Linear
        },
        ["bar"] = new UnitDefinition
        {
            Quantity = Quantity.Pressure,
            Symbol = "bar",
            Name = "Bar",
            FactorToBase = 100000.0,
            OffsetToBase = 0.0,
            Mode = ConversionMode.Linear
        },
        ["atm"] = new UnitDefinition
        {
            Quantity = Quantity.Pressure,
            Symbol = "atm",
            Name = "Atmosphere",
            FactorToBase = 101325.0,
            OffsetToBase = 0.0,
            Mode = ConversionMode.Linear
        },
        ["Torr"] = new UnitDefinition
        {
            Quantity = Quantity.Pressure,
            Symbol = "Torr",
            Name = "Torr",
            FactorToBase = 101325.0 / 760.0,
            OffsetToBase = 0.0,
            Mode = ConversionMode.Linear
        },
        ["psi"] = new UnitDefinition
        {
            Quantity = Quantity.Pressure,
            Symbol = "psi",
            Name = "PoundPerSquareInch",
            FactorToBase = 6894.757293168,
            OffsetToBase = 0.0,
            Mode = ConversionMode.Linear
        }
    };

    // Defensive validation: symbol must be present and factor must not be zero.
    private static void Validate(IReadOnlyDictionary<string, UnitDefinition> all)
    {
        foreach (var unit in all.Values)
        {
            if (string.IsNullOrWhiteSpace(unit.Symbol))
                throw new InvalidOperationException("A unit definition is missing its Symbol.");
            if (unit.FactorToBase == 0)
                throw new InvalidOperationException($"Unit {unit.Symbol} has a zero factor.");
        }
    }
}
