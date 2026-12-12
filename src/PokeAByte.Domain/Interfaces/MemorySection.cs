namespace PokeAByte.Domain.Interfaces;

/// <summary>
/// The memory configuration of the mapper.
/// </summary>
public class MemorySection
{
    /// <summary>
    /// Defines the memory reanges to read from the emulator.
    /// </summary>
    public ReadRange[] ReadRanges { get; init; } = [];
}
