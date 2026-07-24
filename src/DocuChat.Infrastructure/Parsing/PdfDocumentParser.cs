using DocuChat.Application.Abstractions;
using UglyToad.PdfPig;

namespace DocuChat.Infrastructure.Parsing;

/// <summary>
/// Parses PDF files into one <see cref="ParsedPage"/> per page using PdfPig.
/// </summary>
public sealed class PdfDocumentParser : IDocumentParser
{
    public bool CanParse(string fileName) =>
        Path.GetExtension(fileName).Equals(".pdf", StringComparison.OrdinalIgnoreCase);

    public Task<IReadOnlyList<ParsedPage>> ExtractPagesAsync(Stream content, CancellationToken cancellationToken = default)
    {
        // PdfPig's PdfDocument.Open/GetPages API is synchronous; there is no async variant to await.
        using var document = PdfDocument.Open(content);

        var pages = new List<ParsedPage>(document.NumberOfPages);
        foreach (var page in document.GetPages())
        {
            cancellationToken.ThrowIfCancellationRequested();
            pages.Add(new ParsedPage(page.Number, page.Text));
        }

        return Task.FromResult<IReadOnlyList<ParsedPage>>(pages);
    }
}
