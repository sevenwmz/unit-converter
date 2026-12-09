using Microsoft.Extensions.DependencyInjection;
using ConvertEngine.CompoundConverter;
using ConvertEngine.Function;
using ConvertEngine.Interface;
using ConvertEngine.Provider;
using ConvertEngine.Strategy;
using ConvertEngine.UnitConverter;

Console.WriteLine("=== Unit Converter: temperature / length / mass / pressure ===\n");

Console.WriteLine("Supported units:");
Console.WriteLine("  Temperature: K, °C (alias C), °F (alias F)");
Console.WriteLine("  Length: m, cm, mm, in, ft");
Console.WriteLine("  Mass: kg, g, lb");
Console.WriteLine("  Pressure: Pa, mbar, bar, atm, Torr, psi");
Console.WriteLine();

// ---------- Dependency injection assembly ----------
var services = new ServiceCollection();
services.AddSingleton<IUnitDefinitionProvider>(_ => new HardCodedUnitProvider());
services.AddSingleton<IConversionStrategyFactory, ConversionStrategyFactory>();
services.AddSingleton<ICompoundExpressionParser, CompoundExpressionParser>();
services.AddSingleton<UnitConverter>();
services.AddSingleton<CompoundUnitConverter>();

var serviceProvider = services.BuildServiceProvider();
var unit = serviceProvider.GetRequiredService<UnitConverter>();
var compound = serviceProvider.GetRequiredService<CompoundUnitConverter>();

RunDemo(unit, compound);

// ---------- Alternative: manual assembly without the DI container ----------
// The container is the default wiring above. The DI package is not required:
// you can assemble the dependencies manually by constructing the provider,
// factory, parser, and converters directly. The provider can be either the
// hard-coded definitions or the JSON-backed provider:
//
//   var provider = new HardCodedUnitProvider();
//   // var provider = new AppSettingsUnitProvider(
//   //     Path.Combine(AppContext.BaseDirectory, "appsettings.json"));
//
//   var factory = new ConversionStrategyFactory();
//   var parser = new CompoundExpressionParser();
//   var unit = new UnitConverter(provider, factory);
//   var compound = new CompoundUnitConverter(provider, factory, parser);
//
// The same `unit` and `compound` variables are then used by RunDemo(...) and
// the interactive loop below.

// ---------- Interactive input ----------
Console.WriteLine("--- Interactive conversion (enter q to quit) ---");
Console.WriteLine("Pair:     value fromUnit toUnit            e.g. 20 °C K, 1 ft m, 1 kg g, 1 bar Pa");
Console.WriteLine("Compound: value unit [value unit] toUnit   e.g. 1 ft 2 in cm");
Console.WriteLine();

while (true)
{
    Console.Write("> ");
    string? line = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(line) || line.Trim().Equals("q", StringComparison.OrdinalIgnoreCase))
        break;

    var parts = SplitTokens(line);
    for (int i = 0; i < parts.Length; i++)
        parts[i] = NormalizeUnit(parts[i]);

    try
    {
        if (parts.Length >= 3)
        {
            // The last token is the target unit; the rest form the source expression.
            string toSymbol = parts[^1];
            string expression = string.Join(' ', parts[..^1]);
            double result = compound.Convert(expression, toSymbol);
            Console.WriteLine($"{expression} = {result:F4} {toSymbol}");
        }
        else
        {
            Console.WriteLine("Format example: 20 °C K  or  1 ft 2 in cm");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }
}

// ---------- Built-in demo aligned with the test entry points ----------

void RunDemo(UnitConverter unit, CompoundUnitConverter compound)
{
    Console.WriteLine("[Demo]");
    Print(unit, 20, "°C", "°F");
    Print(unit, 20, "°C", "K");
    PrintCompound(compound, "10 m", "in");
    PrintCompound(compound, "1 ft 2 in", "in");
    PrintCompound(compound, "1 ft 2 in", "m");
    PrintCompound(compound, "1 kg", "g");
    PrintCompound(compound, "1 lb", "kg");
    PrintCompound(compound, "1 bar", "Pa");
    PrintCompound(compound, "1 atm", "Pa");
    Console.WriteLine();
}

void Print(UnitConverter unit, double value, string from, string to)
{
    double result = unit.Convert(value, from, to);
    Console.WriteLine($"  {value} {from} = {result:F4} {to}");
}

void PrintCompound(CompoundUnitConverter compound, string expression, string to)
{
    double result = compound.Convert(expression, to);
    Console.WriteLine($"  {expression} = {result:F4} {to}");
}

// Split on regular space, tab, CR/LF, non-breaking space, and full-width space.
string[] SplitTokens(string line)
{
    char[] separators = { ' ', '\t', '\r', '\n', '\u00A0', '\u3000' };
    return line
        .Split(separators, StringSplitOptions.RemoveEmptyEntries)
        .Select(t => t.Trim())
        .Where(t => t.Length > 0)
        .ToArray();
}

// Console-friendly aliases: C/c maps to Celsius, F/f maps to Fahrenheit.
string NormalizeUnit(string token) => token switch
{
    "C" or "c" => "°C",
    "F" or "f" => "°F",
    _ => token
};
