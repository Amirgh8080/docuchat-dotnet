using Microsoft.Extensions.VectorData;

namespace DocuChat.Infrastructure.VectorStore;

/// <summary>
/// Storage schema for a <see cref="DocuChat.Domain.Chunk"/> in Qdrant. Kept separate from the
/// Domain record because the vector store attributes (<see cref="VectorStoreKeyAttribute"/> etc.)
/// are an Infrastructure-only concern; <see cref="QdrantChunkVectorStore"/> maps to/from
/// <see cref="DocuChat.Domain.Chunk"/>.
/// </summary>
/// <remarks>
/// The vector dimensions below (1536) match <see cref="Embeddings.EmbeddingOptions"/>'s default
/// ("text-embedding-3-small"). <see cref="VectorStoreVectorAttribute"/>'s dimensions argument must be
/// a compile-time constant, so if the configured embedding model's output size ever changes, this
/// value must be updated to match (otherwise collection creation via
/// <c>EnsureCollectionExistsAsync</c> will fail).
/// </remarks>
public sealed class QdrantChunkRecord
{
    [VectorStoreKey]
    public Guid Id { get; set; }

    // Guid isn't a supported VectorStoreData type in CommunityToolkit.VectorData.Qdrant 1.0.0
    // (only the [VectorStoreKey] Id may be a Guid) - stored as string, parsed back on read.
    [VectorStoreData]
    public string DocumentId { get; set; } = string.Empty;

    [VectorStoreData]
    public int? Page { get; set; }

    [VectorStoreData]
    public string Text { get; set; } = string.Empty;

    [VectorStoreVector(1536)]
    public ReadOnlyMemory<float> Embedding { get; set; }
}
