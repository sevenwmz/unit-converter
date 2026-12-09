namespace ConvertEngine.Model;

/// <summary>
/// One parsed segment of a compound expression: a value paired with its unit,
/// e.g. the "2 in" part of "10 ft 2 in".
/// </summary>
public sealed class ParsedSegment
{
    /// <summary>The unit attached to <see cref="Value"/>.</summary>
    public double Value { get; init; }

    /// <summary>The numeric amount in <see cref="Unit"/>.</summary>
    public UnitDefinition Unit { get; init; } = null!;
}
