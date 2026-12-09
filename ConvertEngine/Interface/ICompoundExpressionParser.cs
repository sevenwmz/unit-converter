using ConvertEngine.Model;

namespace ConvertEngine.Interface;

/// <summary>
/// Splits a compound expression such as "1 ft 2 in" into value/unit segments.
/// </summary>
public interface ICompoundExpressionParser
{
    /// <summary>Parse <paramref name="expression"/> into segments using the known definitions.</summary>
    IReadOnlyList<ParsedSegment> Parse(string expression, IReadOnlyDictionary<string, UnitDefinition> definitions);
}
