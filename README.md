# Unit Converter

A small .NET 6 conversion library with a thin console client. It converts a
value between units of the same quantity — temperature, length, mass, and
pressure — and rejects conversions between incompatible quantities with an
explicit error.

## Requirements

- [.NET 6 SDK](https://dotnet.microsoft.com/download/dotnet/6.0) or later.

## Dependencies

- The library uses the .NET standard library only.
- The test framework is MSTest 3.1.1 (plus the test SDK and coverlet collector).
- The console client references `Microsoft.Extensions.DependencyInjection` 6.0.1
  solely to assemble the engine; the library itself has no third-party package.
- No existing units library (UnitsNet or similar) is used.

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
│  ├─ Strategy/    # Linear/affine strategies and the mode factory
│  ├─ Function/     # Free-text compound expression parser
│  ├─ Provider/     # Unit definition providers (hard-coded, JSON-backed)
│  ├─ UnitConverter/# Single-value converter bridged through the base unit
│  ├─ CompoundConverter/ # Multi-segment compound expression converter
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

## Conversion Model

Each quantity has one base unit; every other unit bridges to it with a
factor and optional offset:

- Linear: `base = value * FactorToBase`, back: `value = base / FactorToBase`.
- Affine: `base = value * FactorToBase + OffsetToBase`, back:
  `value = (base - OffsetToBase) / FactorToBase`.

Temperature is affine (it carries a zero-point offset); length, mass, and
pressure are linear.

### Precision and Rounding

- Internal arithmetic uses `double`.
- Tests compare with a tolerance of `1e-6`; the console client formats
  results to four decimal places.

## Free-Text Parsing

A compound expression such as `10 ft 2 in` is split on whitespace (spaces,
tabs, CR/LF, non-breaking and full-width spaces) into value/unit pairs.
Numbers are parsed with the invariant culture. A malformed expression throws
`InvalidUnitExpressionException`; a symbol missing from the definitions
throws `UnknownUnitException`.

## Unit Definitions Provider

`IUnitDefinitionProvider` supplies the symbol-indexed definition table. Two
implementations are provided:

- `HardCodedUnitProvider` groups units by quantity (temperature, length, mass,
  pressure) and concatenates them; adding a unit is a local change inside one
  group, with no change to conversion logic.
- `AppSettingsUnitProvider` reads the same shape of definitions from
  `appsettings.json` (System.Text.Json, string enum conversion).

Lookup is case-insensitive.

## Single-Value Converter

`UnitConverter.Convert(value, fromSymbol, toSymbol)` looks both symbols up in
the provider table, rejects unknown symbols with `UnknownUnitException`, and
rejects conversions between different quantities with
`IncompatibleUnitsException`. Matching units are bridged through the base unit
by the resolved strategy.

## Compound Converter

`CompoundUnitConverter.Convert(expression, toSymbol)` parses a multi-segment
expression such as `10 ft 2 in`, sums each segment in the base unit, and
converts the total to the target unit. Segments of different quantities, or a
target from another quantity, raise `IncompatibleUnitsException`.

## Console Client

`Program.cs` assembles the engine through the DI container, runs a built-in demo
aligned with the test anchors, and then enters an interactive loop:

- A pair `value fromUnit toUnit` (e.g. `20 °C K`) and a compound expression
  `1 ft 2 in cm` are both accepted; the last token is the target unit.
- Temperature aliases are normalized: `C`/`c` maps to `°C`, `F`/`f` to `°F`;
  other symbols are matched case-insensitively.
- Results are formatted to four decimal places; converter exceptions are printed
  as friendly error messages without crashing the loop.

The DI container is an assembly convenience, not a hard requirement: the engine
can be wired manually by constructing the provider (`HardCodedUnitProvider` or
`AppSettingsUnitProvider`), strategy factory, parser, and both converters
directly. A commented manual-wiring snippet is left in `Program.cs`.

## Assumptions and Omissions

- Arithmetic uses `double`; the console formats results to four decimal places
  and tests compare with a `1e-6` tolerance. `decimal` was not adopted.
- Supported quantities are temperature, length, mass, and pressure. Volume,
  force, and other quantities are out of scope.
- Unit-system presets (e.g. default SI vs. US units) and localized unit names
  are not implemented.
- Compound free-text input such as `10 ft 2 in` is supported; a single
  value/unit pair is the common case.

## Development Notes

- **Process:** the library was built test-first. Each component (strategy,
  parser, provider, converter) landed as a red test commit followed by a green
  implementation commit; the commit history shows the red-green sequence.
- **Next steps:** switch the arithmetic to `decimal` if financial or
  high-precision use is expected; add unit-system presets (SI vs. US units);
  expose a configuration flag to choose between the hard-coded and JSON
  provider; add more quantities beyond temperature, length, mass, and pressure.

## AI Usage

- **Tool:** Doubao AI assistant (豆包), paired with the local VS2022 / .NET 6
  workflow on Windows.
- **What it touched:** solution and project scaffolding, red test drafts, green
  implementation drafts, the README draft, and review of the conversion anchors.
  Every line was owned and verified locally; the build and test state were
  checked on the machine, not assumed from the draft.
- **Representative prompts:**
  - "Build test-first: write failing tests for the linear and affine strategies
    before any implementation."
  - "Implement the compound expression parser: split on multiple whitespace
    kinds, parse numbers with the invariant culture, and reject unknown units."
  - "Assemble the provider, strategy factory, parser, and both converters in the
    console client behind constructor injection."
  - "Verify the temperature, length, mass, and pressure anchor values against
    the specified definitions."
- **Judgement:**
  - **Kept:** constructor injection, interface-driven decoupling, a factory that
    caches the two stateless strategies, and tests split by component rather than
    by quantity.
  - **Adapted:** temperature console aliases are normalized in the client layer,
    so the engine stays unit-symbol clean.
  - **Rejected:** an abstract base-class inheritance hierarchy; storing
    conversion formulas as strings in configuration; a custom dictionary
    extension. The arithmetic stays on `double` for this submission; `decimal`
    is a listed next step.

## Time Spent

- Total: about 3.5 hours.
  - Reading and understanding the requirements: ~40 minutes.
  - Validating the requirements, implementing the code, debugging, and adjusting
    the design: ~2 hours.
  - AI-assisted development, including the automated operations driven through
    Doubao: ~0.5+ hours.
