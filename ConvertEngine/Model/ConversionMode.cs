namespace ConvertEngine.Model;

/// <summary>
/// How a unit relates to its quantity's base unit.
/// <see cref="Linear"/> scales by a factor only;
/// <see cref="Affine"/> applies a factor plus an offset (temperature scales).
/// </summary>
public enum ConversionMode
{
    Linear = 0,
    Affine = 1
}
