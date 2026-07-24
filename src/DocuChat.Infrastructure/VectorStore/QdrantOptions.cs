namespace DocuChat.Infrastructure.VectorStore;

/// <summary>
/// Configuration for the Qdrant collection that stores <see cref="DocuChat.Domain.Chunk"/> vectors.
/// Bound from the "Qdrant" configuration section. Endpoint uses Qdrant's gRPC port (6334) since
/// the vector store client talks gRPC, not the REST port (6333).
/// </summary>
public sealed class QdrantOptions
{
    public const string SectionName = "Qdrant";

    public string Endpoint { get; set; } = "http://localhost:6334";

    public string CollectionName { get; set; } = "docuchat-chunks";
}
