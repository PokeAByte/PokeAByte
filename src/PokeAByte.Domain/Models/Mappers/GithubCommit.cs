using System.Text.Json.Serialization;

namespace PokeAByte.Domain.Models.Mappers;

public sealed record GithubCommit([property: JsonPropertyName("sha")] string Hash);
