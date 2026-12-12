namespace PokeAByte.Domain.Interfaces;

/// <summary>
/// A range of memory to read from the emulator.
/// </summary>
public readonly struct ReadRange
{
    /// <summary>
    /// The address to start reading from.
    /// </summary>
    public uint Start { get; init; }
    /// <summary>
    /// The address to stop reading at, inclusive.
    /// </summary>
    public uint End { get; init; }
}
