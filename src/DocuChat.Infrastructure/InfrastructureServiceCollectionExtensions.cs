using DocuChat.Application.Abstractions;
using DocuChat.Infrastructure.Embeddings;
using DocuChat.Infrastructure.Parsing;
using DocuChat.Infrastructure.VectorStore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DocuChat.Infrastructure;

public static class InfrastructureServiceCollectionExtensions
{
    /// <summary>
    /// Registers the ingestion-side Infrastructure implementations (document parsers, embedding
    /// service, chunk vector store) so <c>DocumentIngestionService</c> (Application) is fully
    /// resolvable. None of these registrations touch the network or a live service at container
    /// build time - only when ingestion actually runs (parsing a stream, embedding text, or
    /// upserting to Qdrant) - so this stays safe to call with zero secrets/services configured
    /// (e.g. in CI).
    /// </summary>
    public static IServiceCollection AddIngestionInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var aiProviderOptions = configuration.GetSection(AiProviderOptions.SectionName).Get<AiProviderOptions>()
            ?? new AiProviderOptions();
        var embeddingOptions = configuration.GetSection(EmbeddingOptions.SectionName).Get<EmbeddingOptions>()
            ?? new EmbeddingOptions();
        var qdrantOptions = configuration.GetSection(QdrantOptions.SectionName).Get<QdrantOptions>()
            ?? new QdrantOptions();

        services.AddSingleton<IDocumentParser, PdfDocumentParser>();
        services.AddSingleton<IDocumentParser, TxtDocumentParser>();
        services.AddSingleton<IDocumentParser, DocxDocumentParser>();

        services.AddSingleton<IEmbeddingService>(_ => new OpenAiEmbeddingService(aiProviderOptions, embeddingOptions));
        services.AddSingleton<IChunkVectorStore>(_ => new QdrantChunkVectorStore(qdrantOptions));

        return services;
    }
}
