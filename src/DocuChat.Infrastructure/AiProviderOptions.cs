namespace DocuChat.Infrastructure;

public sealed class AiProviderOptions
{
    public const string SectionName = "AiProvider";

    public string Provider { get; set; } = "OpenAI";
    public OpenAiOptions OpenAI { get; set; } = new();
    public AzureOpenAiOptions AzureOpenAI { get; set; } = new();
}

public sealed class OpenAiOptions
{
    public string ModelId { get; set; } = "gpt-4o-mini";
    public string ApiKey { get; set; } = string.Empty;
}

public sealed class AzureOpenAiOptions
{
    public string DeploymentName { get; set; } = string.Empty;
    public string Endpoint { get; set; } = string.Empty;
    public string ApiKey { get; set; } = string.Empty;
}
