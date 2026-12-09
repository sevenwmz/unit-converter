namespace ConvertEngine.Utilities;

/// <summary>
/// Thrown when a unit symbol cannot be found in the definition table.
/// </summary>
public sealed class UnknownUnitException : Exception
{
    /// <summary>The unknown unit symbol that was requested.</summary>
    public string Symbol { get; }

    public UnknownUnitException(string symbol)
        : base($"Unknown unit: {symbol}")
    {
        Symbol = symbol;
    }
}
