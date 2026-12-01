using System.ClientModel;
using AiGateway.Configuration;
using Amazon;
using Amazon.BedrockRuntime;
using Microsoft.Extensions.AI;
using OllamaSharp;
using OpenAI;

namespace AiGateway.Providers;

/// <summary>
/// Module 02. Creates a provider-specific client and hides it behind <see cref="IChatClient"/>,
/// so nothing else in the gateway knows which vendor it is talking to.
/// </summary>
public static class ChatClientFactory
{
    public const string DefaultOllamaEndpoint = "http://localhost:11434";

    /// <summary>
    /// Supported types (case-insensitive):
    ///  - "ollama":  OllamaSharp's <see cref="OllamaApiClient"/>. Endpoint defaults to http://localhost:11434.
    ///  - "openai":  any OpenAI-compatible API (OpenAI, Gemini's compatibility endpoint, LM Studio, vLLM…).
    ///               Requires ApiKey. Endpoint is optional (null = api.openai.com).
    ///  - "bedrock": AWS Bedrock Converse API via AWS.Bedrock.MEAI. Uses the normal AWS credential chain.
    ///               Region defaults to us-east-1. COSTS MONEY when called.
    /// Throws <see cref="ArgumentException"/> for a missing model or missing OpenAI key,
    /// and <see cref="NotSupportedException"/> for an unknown type.
    /// </summary>
    public static IChatClient Create(ProviderOptions options)
    {
        // TODO LAB 02.1: validate, then switch on options.Type and return the right IChatClient.
        throw new NotImplementedException("LAB 02.1: validate, then switch on options.Type and return the right IChatClient.");
    }

    /// <summary>Embedding generators for RAG (Module 08). Provided for you.</summary>
    public static IEmbeddingGenerator<string, Embedding<float>> CreateEmbeddingGenerator(ProviderOptions options) =>
        options.Type.Trim().ToLowerInvariant() switch
        {
            "ollama" => new OllamaApiClient(new Uri(options.Endpoint ?? DefaultOllamaEndpoint), options.Model),
            "openai" => new OpenAIClient(
                    new ApiKeyCredential(options.ApiKey ?? throw new ArgumentException("ApiKey required")),
                    options.Endpoint is null ? new OpenAIClientOptions() : new OpenAIClientOptions { Endpoint = new Uri(options.Endpoint) })
                .GetEmbeddingClient(options.Model)
                .AsIEmbeddingGenerator(),
            "bedrock" => new AmazonBedrockRuntimeClient(RegionEndpoint.GetBySystemName(options.Region ?? "us-east-1"))
                .AsIEmbeddingGenerator(options.Model),
            _ => throw new NotSupportedException($"Unknown provider type '{options.Type}'."),
        };
}
