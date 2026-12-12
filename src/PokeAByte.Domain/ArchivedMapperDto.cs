using PokeAByte.Domain.Models.Mappers;

namespace PokeAByte.Domain;

public sealed record ArchivedMapperFile(string Path, MapperFile Mapper);