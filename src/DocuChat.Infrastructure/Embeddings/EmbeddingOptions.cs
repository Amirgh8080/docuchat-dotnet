namespace DocuChat.Infrastructure.Embeddings;

/// <summary>
/// Configuration for the embedding model used during ingestion. Kept separate from
/// <see cref="AiProviderOptions"/> because the chat model (e.g. gpt-4o-mini) and the
/// embedding model (e.g. text-embedding-3-small) are usually different deployments/model ids,
/// even though both share the same provider/credentials in <see cref="AiProviderOptions"/>.
/// </summary>
public sealed class EmbeddingOptions
{
    public const string SectionName = "Embedding";

    /// <summary>
    /// The embedding model id (OpenAI) or deployment name (Azure OpenAI) to use.
    /// </summary>
    public string ModelId { get; set; } = "text-embedding-3-small";

    /// <summary>
    /// Number of dimensions produced by <see cref="ModelId"/>. Must match the Qdrant collection's
    /// vector size. Defaults to the output size of "text-embedding-3-small".
    /// </summary>
    public int Dimensions { get; set; } = 1536;
}
