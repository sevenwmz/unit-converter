# Unit Converter

A small .NET 6 conversion library with a thin console client. It converts a
value between units of the same quantity — temperature, length, mass, and
pressure — and rejects conversions between incompatible quantities with an
explicit error.

## Requirements

- [.NET 6 SDK](https://dotnet.microsoft.com/download/dotnet/6.0) or later.

## Build, Run, Test

```bash
# Build the solution
dotnet build ConvertEngine.sln

# Run the console client
dotnet run --project ConvertEngine/ConvertEngine.csproj

# Run all tests
dotnet test ConvertEngine.sln
```

## Project Structure

```
unit-converter/
├─ ConvertEngine/   # Conversion library + console client (Exe)
│  ├─ Model/       # Domain types: quantity, mode, unit definition, segment
│  ├─ Interface/   # Provider, strategy, factory, parser contracts
│  └─ Utilities/   # Conversion-specific exceptions
└─ ConvertTest/     # MSTest test project
```

## Domain Model

The engine treats quantity, unit, name, and symbol as first-class concepts
rather than strings scattered through the conversion logic.

- `Quantity`: Temperature, Length, Mass, Pressure — units of different
  quantities are never interchangeable.
- `ConversionMode`: `Linear` (factor only) or `Affine` (factor plus offset,
  used by temperature scales).
- `UnitDefinition`: a named unit tied to one quantity, with the bridge to the
  quantity's base unit: `base = value * FactorToBase + OffsetToBase`.
- `ParsedSegment`: one value/unit pair in a compound expression, e.g. the
  "2 in" part of "10 ft 2 in".

Models are immutable (`init` properties); conversion formulas live in the
strategy layer, not in the model.


## Architecture

The engine depends on interfaces, not on concrete providers or strategies:

- `IUnitDefinitionProvider` — where unit definitions come from.
- `IConversionStrategy` — linear vs. affine conversion to/from the base unit.
- `IConversionStrategyFactory` — picks the strategy for a unit's mode.
- `ICompoundExpressionParser` — turns free-text compound expressions into segments.

Concrete implementations are swapped in behind these contracts; adding a new
unit or a new definition source does not change the converter logic.

