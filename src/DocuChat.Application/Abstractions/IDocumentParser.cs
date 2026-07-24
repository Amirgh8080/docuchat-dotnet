namespace DocuChat.Application.Abstractions;

public sealed record ParsedPage(int PageNumber, string Text);

public interface IDocumentParser
{
    bool CanParse(string fileName);

    Task<IReadOnlyList<ParsedPage>> ExtractPagesAsync(Stream content, CancellationToken cancellationToken = default);
}
