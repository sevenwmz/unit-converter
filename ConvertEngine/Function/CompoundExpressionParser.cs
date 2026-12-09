using System.Globalization;
using ConvertEngine.Interface;
using ConvertEngine.Model;
using ConvertEngine.Utilities;

namespace ConvertEngine.Function;

/// <summary>
/// Splits a compound expression such as "1 ft 2 in" into value/unit segments.
/// </summary>
public sealed class CompoundExpressionParser : ICompoundExpressionParser
{
    // Covers regular space, tab, CR, LF, non-breaking space, and full-width space.
    private static readonly char[] Separators =
        { ' ', '\t', '\r', '\n', '\u00A0', '\u3000' };

    public IReadOnlyList<ParsedSegment> Parse(
        string expression,
        IReadOnlyDictionary<string, UnitDefinition> definitions)
    {
        if (string.IsNullOrWhiteSpace(expression))
            throw new InvalidUnitExpressionException(expression ?? string.Empty);

        string[] tokens = expression
            .Split(Separators, StringSplitOptions.RemoveEmptyEntries)
            .Select(t => t.Trim())
            .Where(t => t.Length > 0)
            .ToArray();

        // Tokens must be paired: value, unit, value, unit, ...
        if (tokens.Length == 0 || tokens.Length % 2 != 0)
            throw new InvalidUnitExpressionException(expression, tokens);

        var segments = new List<ParsedSegment>(tokens.Length / 2);

        for (int i = 0; i < tokens.Length; i += 2)
        {
            string numberToken = tokens[i];
            string unitToken = tokens[i + 1];

            if (!double.TryParse(numberToken, NumberStyles.Float, CultureInfo.InvariantCulture, out double value))
                throw new InvalidUnitExpressionException(expression);

            if (!definitions.TryGetValue(unitToken, out var unit))
                throw new UnknownUnitException(unitToken);

            segments.Add(new ParsedSegment { Value = value, Unit = unit });
        }

        return segments;
    }
}
