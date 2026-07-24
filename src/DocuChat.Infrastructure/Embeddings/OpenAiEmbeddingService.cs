using System.ClientModel;
using Azure.AI.OpenAI;
using DocuChat.Application.Abstractions;
using Microsoft.Extensions.AI;
using OpenAI;

namespace DocuChat.Infrastructure.Embeddings;

/// <summary>
/// <see cref="IEmbeddingService"/> backed by the OpenAI or Azure OpenAI embeddings API, chosen the
/// same way <see cref="SemanticKernelExtensions"/> picks a chat completion provider (branch on
/// <see cref="AiProviderOptions.Provider"/>).
/// </summary>
/// <remarks>
/// The underlying <see cref="IEmbeddingGenerator{TInput,TEmbedding}"/> is built lazily on first use
/// rather than in the constructor: constructing it eagerly with an empty/missing API key would
/// either throw immediately or silently produce a client that can never work, which would break
/// DI-container construction in environments (CI, unit tests) that have zero secrets configured.
/// Only <see cref="EmbedAsync"/> - which is never called unless ingestion actually runs - can throw.
/// </remarks>
public sealed class OpenAiEmbeddingService : IEmbeddingService
{
    private readonly AiProviderOptions _aiProviderOptions;
    private readonly EmbeddingOptions _embeddingOptions;
    private readonly Lazy<IEmbeddingGenerator<string, Embedding<float>>> _generator;

    public OpenAiEmbeddingService(AiProviderOptions aiProviderOptions, EmbeddingOptions embeddingOptions)
    {
        _aiProviderOptions = aiProviderOptions;
        _embeddingOptions = embeddingOptions;
        _generator = new Lazy<IEmbeddingGenerator<string, Embedding<float>>>(CreateGenerator);
    }

    public async Task<ReadOnlyMemory<float>> EmbedAsync(string text, CancellationToken cancellationToken = default)
    {
        return await _generator.Value.GenerateVectorAsync(text, cancellationToken: cancellationToken);
    }

    private IEmbeddingGenerator<string, Embedding<float>> CreateGenerator()
    {
        if (string.Equals(_aiProviderOptions.Provider, "AzureOpenAI", StringComparison.OrdinalIgnoreCase))
        {
            if (string.IsNullOrWhiteSpace(_aiProviderOptions.AzureOpenAI.ApiKey)
                || string.IsNullOrWhiteSpace(_aiProviderOptions.AzureOpenAI.Endpoint))
            {
                throw new InvalidOperationException(
                    "AzureOpenAI embeddings are not configured. Set AiProvider:AzureOpenAI:Endpoint and " +
                    "AiProvider:AzureOpenAI:ApiKey (and Embedding:ModelId to the embedding deployment name) " +
                    "before ingesting documents.");
            }

            var azureClient = new AzureOpenAIClient(
                new Uri(_aiProviderOptions.AzureOpenAI.Endpoint),
                new ApiKeyCredential(_aiProviderOptions.AzureOpenAI.ApiKey));

            // For Azure, ModelId is used as the embedding *deployment* name.
            return azureClient.GetEmbeddingClient(_embeddingOptions.ModelId).AsIEmbeddingGenerator();
        }

        if (string.IsNullOrWhiteSpace(_aiProviderOptions.OpenAI.ApiKey))
        {
            throw new InvalidOperationException(
                "OpenAI embeddings are not configured. Set AiProvider:OpenAI:ApiKey before ingesting documents.");
        }

        var openAiClient = new OpenAIClient(new ApiKeyCredential(_aiProviderOptions.OpenAI.ApiKey));
        return openAiClient.GetEmbeddingClient(_embeddingOptions.ModelId).AsIEmbeddingGenerator();
    }
}
