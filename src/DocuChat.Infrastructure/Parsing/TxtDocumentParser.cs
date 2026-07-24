using DocuChat.Application.Abstractions;

namespace DocuChat.Infrastructure.Parsing;

/// <summary>
/// Parses plain-text files as a single page. <see cref="ParsedPage.PageNumber"/> is a non-nullable
/// int in the frozen Application contract, so a single-page document is reported as page 1 (there
/// is no null-page concept to fall back to).
/// </summary>
public sealed class TxtDocumentParser : IDocumentParser
{
    public bool CanParse(string fileName) =>
        Path.GetExtension(fileName).Equals(".txt", StringComparison.OrdinalIgnoreCase);

    public async Task<IReadOnlyList<ParsedPage>> ExtractPagesAsync(Stream content, CancellationToken cancellationToken = default)
    {
        using var reader = new StreamReader(content, leaveOpen: true);
        var text = await reader.ReadToEndAsync(cancellationToken);

        return [new ParsedPage(1, text)];
    }
}
