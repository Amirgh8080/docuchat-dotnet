using DocuChat.Application.Abstractions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace DocuChat.Tests.Api;

/// <summary>
/// <see cref="WebApplicationFactory{TEntryPoint}"/> for the <c>POST /documents</c> endpoint that
/// swaps the real <see cref="IEmbeddingService"/> (OpenAI/Azure OpenAI) and
/// <see cref="IChunkVectorStore"/> (Qdrant) for in-memory fakes, so these tests need no real API
/// key and no real Qdrant instance. Document parsers (<c>PdfDocumentParser</c>,
/// <c>TxtDocumentParser</c>, <c>DocxDocumentParser</c>) stay real - they are pure local parsing
/// logic worth exercising for real.
/// </summary>
public sealed class DocumentsApiFactory : WebApplicationFactory<Program>
{
    public FakeChunkVectorStore VectorStore { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            services.RemoveAll<IEmbeddingService>();
            services.AddSingleton<IEmbeddingService, FakeEmbeddingService>();

            services.RemoveAll<IChunkVectorStore>();
            services.AddSingleton<IChunkVectorStore>(VectorStore);
        });
    }
}
