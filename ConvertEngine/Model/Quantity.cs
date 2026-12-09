namespace ConvertEngine.Model;

/// <summary>
/// The physical quantity a unit belongs to. Units of different quantities
/// are never convertible to one another.
/// </summary>
public enum Quantity
{
    Temperature = 0,
    Length = 1,
    Mass = 2,
    Pressure = 3
}
