using System.Text.Json;
using System.Text.Json.Serialization;
using ConvertEngine.Interface;
using ConvertEngine.Model;

namespace ConvertEngine.Provider;

/// <summary>
/// Loads unit definitions from a JSON configuration file.
/// </summary>
public sealed class AppSettingsUnitProvider : IUnitDefinitionProvider
{
    private readonly IReadOnlyDictionary<string, UnitDefinition> _definitions;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public AppSettingsUnitProvider(string? filePath = null)
    {
        filePath ??= Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        if (!File.Exists(filePath))
            throw new FileNotFoundException($"Configuration file not found: {filePath}", filePath);

        string json = File.ReadAllText(filePath);
        var configuration = JsonSerializer.Deserialize<UnitConfiguration>(json, JsonOptions)
            ?? throw new InvalidOperationException("Failed to parse the configuration file.");

        _definitions = BuildDictionary(configuration.Units);
    }

    public IReadOnlyDictionary<string, UnitDefinition> GetDefinitions() => _definitions;

    private static IReadOnlyDictionary<string, UnitDefinition> BuildDictionary(IEnumerable<UnitDefinition> units)
    {
        var dictionary = new Dictionary<string, UnitDefinition>(StringComparer.OrdinalIgnoreCase);

        foreach (var unit in units)
        {
            if (string.IsNullOrWhiteSpace(unit.Symbol))
                throw new InvalidOperationException("A unit definition is missing its Symbol.");
            if (unit.FactorToBase == 0)
                throw new InvalidOperationException($"Unit {unit.Symbol} has a zero factor.");
            if (dictionary.ContainsKey(unit.Symbol))
                throw new InvalidOperationException($"Duplicate unit symbol: {unit.Symbol}");

            dictionary[unit.Symbol] = unit;
        }

        if (dictionary.Count == 0)
            throw new InvalidOperationException("The configuration file contains no unit definitions.");

        return dictionary;
    }

    private sealed class UnitConfiguration
    {
        public List<UnitDefinition> Units { get; init; } = new();
    }
}
