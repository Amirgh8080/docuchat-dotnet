using DocuChat.Application.Abstractions;
using DocuChat.Domain;

namespace DocuChat.Tests.Api;

/// <summary>
/// Fake <see cref="IEmbeddingService"/> that never calls a real OpenAI/Azure OpenAI endpoint -
/// returns a small fixed-size vector for any input text.
/// </summary>
public sealed class FakeEmbeddingService : IEmbeddingService
{
    public Task<ReadOnlyMemory<float>> EmbedAsync(string text, CancellationToken cancellationToken = default) =>
        Task.FromResult<ReadOnlyMemory<float>>(new float[] { 0.1f, 0.2f, 0.3f });
}

/// <summary>
/// Fake <see cref="IChunkVectorStore"/> that records upserted chunks in memory instead of talking
/// to a real Qdrant instance.
/// </summary>
public sealed class FakeChunkVectorStore : IChunkVectorStore
{
    public List<Chunk> UpsertedChunks { get; } = [];

    public Task UpsertAsync(IEnumerable<Chunk> chunks, CancellationToken cancellationToken = default)
    {
        UpsertedChunks.AddRange(chunks);
        return Task.CompletedTask;
    }
}
