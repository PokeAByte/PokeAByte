namespace PokeAByte.Web.Models;

public sealed record PropertyUpdateModel(string Path, string Value, bool IsFrozen);
