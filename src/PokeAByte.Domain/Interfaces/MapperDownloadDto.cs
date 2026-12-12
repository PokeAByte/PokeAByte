namespace PokeAByte.Domain.Interfaces;

public sealed record MapperDownloadDto(
    string RelativeXmlPath,
    string XmlData,
    string RelativeJsPath,
    string JsData
);
