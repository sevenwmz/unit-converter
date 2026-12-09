using ConvertEngine.Model;

namespace ConvertEngine.Interface;

/// <summary>
/// Supplies the unit definitions the engine uses. The conversion logic depends
/// on this abstraction only, not on whether the rules come from hard-coded
/// values, a configuration file, or a database.
/// </summary>
public interface IUnitDefinitionProvider
{
    /// <summary>All definitions indexed by their unit symbol.</summary>
    IReadOnlyDictionary<string, UnitDefinition> GetDefinitions();
}
