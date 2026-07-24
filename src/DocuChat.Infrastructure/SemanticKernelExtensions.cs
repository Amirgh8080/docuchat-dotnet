using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Connectors.AzureOpenAI;
using Microsoft.SemanticKernel.Connectors.OpenAI;

namespace DocuChat.Infrastructure;

public static class SemanticKernelExtensions
{
    public static IServiceCollection AddSemanticKernel(this IServiceCollection services, IConfiguration configuration)
    {
        var options = configuration.GetSection(AiProviderOptions.SectionName).Get<AiProviderOptions>()
            ?? new AiProviderOptions();

        services.AddSingleton(options);

        services.AddSingleton(_ =>
        {
            var builder = Kernel.CreateBuilder();

            // No key configured (e.g. local build/CI without secrets) -> still build a
            // usable Kernel with no chat completion service registered, rather than
            // failing the whole app at startup.
            if (string.Equals(options.Provider, "AzureOpenAI", StringComparison.OrdinalIgnoreCase))
            {
                if (!string.IsNullOrWhiteSpace(options.AzureOpenAI.ApiKey))
                {
                    builder.AddAzureOpenAIChatCompletion(
                        deploymentName: options.AzureOpenAI.DeploymentName,
                        endpoint: options.AzureOpenAI.Endpoint,
                        apiKey: options.AzureOpenAI.ApiKey);
                }
            }
            else if (!string.IsNullOrWhiteSpace(options.OpenAI.ApiKey))
            {
                builder.AddOpenAIChatCompletion(
                    modelId: options.OpenAI.ModelId,
                    apiKey: options.OpenAI.ApiKey);
            }

            return builder.Build();
        });

        return services;
    }
}
