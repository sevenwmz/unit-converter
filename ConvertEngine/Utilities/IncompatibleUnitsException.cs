namespace ConvertEngine.Utilities;

/// <summary>
/// Thrown when a conversion is attempted between units of different
/// quantities, e.g. length to mass.
/// </summary>
public sealed class IncompatibleUnitsException : Exception
{
    /// <summary>The source unit name.</summary>
    public string FromName { get; }

    /// <summary>The target unit name.</summary>
    public string ToName { get; }

    public IncompatibleUnitsException(string fromName, string toName)
        : base($"Cannot convert {fromName} to {toName}: they belong to different quantities.")
    {
        FromName = fromName;
        ToName = toName;
    }
}
