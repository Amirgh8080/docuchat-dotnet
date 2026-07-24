using DocumentFormat.OpenXml.Packaging;
using DocuChat.Application.Abstractions;

namespace DocuChat.Infrastructure.Parsing;

/// <summary>
/// Parses .docx files as a single page using DocumentFormat.OpenXml. OpenXML has no reliable
/// concept of a rendered page boundary without a layout engine, so (like <see cref="TxtDocumentParser"/>)
/// the whole document body is reported as page 1.
/// </summary>
public sealed class DocxDocumentParser : IDocumentParser
{
    public bool CanParse(string fileName) =>
        Path.GetExtension(fileName).Equals(".docx", StringComparison.OrdinalIgnoreCase);

    public Task<IReadOnlyList<ParsedPage>> ExtractPagesAsync(Stream content, CancellationToken cancellationToken = default)
    {
        using var document = WordprocessingDocument.Open(content, isEditable: false);
        var body = document.MainDocumentPart?.Document?.Body;
        var text = body?.InnerText ?? string.Empty;

        return Task.FromResult<IReadOnlyList<ParsedPage>>([new ParsedPage(1, text)]);
    }
}
