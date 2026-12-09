namespace ConvertEngine.Utilities;

/// <summary>
/// Thrown when a compound unit expression cannot be parsed, for example
/// tokens are not paired or a number cannot be parsed.
/// </summary>
public sealed class InvalidUnitExpressionException : Exception
{
    /// <summary>The original expression that failed to parse.</summary>
    public string Expression { get; }

    /// <summary>The tokens produced by splitting the expression, if any.</summary>
    public IReadOnlyList<string>? Tokens { get; }

    public InvalidUnitExpressionException(string expression)
        : base($"Cannot parse the unit expression: \"{expression}\". Expected pairs of value and unit, e.g. 1 ft 2 in.")
    {
        Expression = expression;
    }

    public InvalidUnitExpressionException(string expression, IReadOnlyList<string> tokens)
        : base($"Cannot parse the unit expression: \"{expression}\". Tokens [{string.Join(", ", tokens)}] ({tokens.Count} tokens; an even number of value/unit pairs is required).")
    {
        Expression = expression;
        Tokens = tokens;
    }
}
