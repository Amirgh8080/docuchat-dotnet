using DocuChat.Domain;
using DocuChat.Infrastructure.VectorStore;
using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Containers;
using Qdrant.Client;

namespace DocuChat.Tests.Infrastructure;

/// <summary>
/// Real integration test for <see cref="QdrantChunkVectorStore.UpsertAsync"/> against an actual
/// Qdrant instance, run via Testcontainers (there is no dedicated Testcontainers.Qdrant module, so
/// the container is built by hand from the "qdrant/qdrant" image). Requires Docker to be available;
/// no fakes/mocks are involved here - this exercises the real Qdrant.Client/gRPC wire path.
/// </summary>
public sealed class QdrantChunkVectorStoreTests : IAsyncLifetime
{
    // gRPC port - QdrantChunkVectorStore talks to Qdrant via Qdrant.Client, which uses gRPC (6334),
    // not the REST port (6333). See QdrantOptions' remarks.
    private const int GrpcPort = 6334;

    private readonly IContainer _qdrantContainer = new ContainerBuilder("qdrant/qdrant:latest")
        .WithPortBinding(GrpcPort, assignRandomHostPort: true)
        .WithWaitStrategy(Wait.ForUnixContainer().UntilInternalTcpPortIsAvailable(GrpcPort))
        .Build();

    public Task InitializeAsync() => _qdrantContainer.StartAsync();

    public Task DisposeAsync() => _qdrantContainer.DisposeAsync().AsTask();

    [Fact]
    public async Task UpsertAsync_WritesChunksToQdrant_AndCollectionReflectsExpectedPointCount()
    {
        var endpoint = $"http://{_qdrantContainer.Hostname}:{_qdrantContainer.GetMappedPublicPort(GrpcPort)}";
        var collectionName = $"docuchat-chunks-test-{Guid.NewGuid():N}";
        var options = new QdrantOptions { Endpoint = endpoint, CollectionName = collectionName };
        var sut = new QdrantChunkVectorStore(options);

        var documentId = Guid.NewGuid();
        var chunks = new[]
        {
            new Chunk(Guid.NewGuid(), documentId, 1, "first hand-made chunk", CreateFakeEmbedding(seed: 1f)),
            new Chunk(Guid.NewGuid(), documentId, 2, "second hand-made chunk", CreateFakeEmbedding(seed: 2f)),
        };

        await sut.UpsertAsync(chunks);

        using var verificationClient = new QdrantClient(new Uri(endpoint));
        var pointCount = await verificationClient.CountAsync(collectionName);

        Assert.Equal((ulong)chunks.Length, pointCount);
    }

    /// <summary>
    /// Hand-made embedding of the exact dimensionality <see cref="QdrantChunkRecord"/> bakes in via
    /// its <c>[VectorStoreVector(1536)]</c> attribute - not a real OpenAI call.
    /// </summary>
    private static ReadOnlyMemory<float> CreateFakeEmbedding(float seed)
    {
        var vector = new float[1536];
        Array.Fill(vector, seed);
        return vector;
    }
}
