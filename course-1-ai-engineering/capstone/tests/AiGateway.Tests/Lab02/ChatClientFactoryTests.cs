using AiGateway.Configuration;
using AiGateway.Providers;

namespace AiGateway.Tests.Lab02;

[Trait("Lab", "02"), Trait("Step", "02.1")]
public class ChatClientFactoryTests
{
    private static ChatClientMetadata Meta(IChatClient c) => c.GetService<ChatClientMetadata>()!;

    [Fact]
    public void Ollama_uses_the_given_model_and_endpoint()
    {
        using var c = ChatClientFactory.Create(new ProviderOptions { Type = "ollama", Endpoint = "http://gpu-box:11434", Model = "qwen3:8b" });
        Assert.Equal("qwen3:8b", Meta(c).DefaultModelId);
        Assert.Equal("ollama", Meta(c).ProviderName);
        Assert.StartsWith("http://gpu-box:11434", Meta(c).ProviderUri!.ToString());
    }

    [Fact]
    public void Ollama_endpoint_defaults_to_localhost()
    {
        using var c = ChatClientFactory.Create(new ProviderOptions { Type = "OLLAMA", Model = "qwen3:1.7b" });
        Assert.StartsWith("http://localhost:11434", Meta(c).ProviderUri!.ToString());
    }

    [Fact]
    public void OpenAI_compatible_endpoint_and_model_are_used()
    {
        using var c = ChatClientFactory.Create(new ProviderOptions
        {
            Type = "openai", Endpoint = "https://generativelanguage.googleapis.com/v1beta/openai/", Model = "gemini-flash", ApiKey = "not-a-real-key",
        });
        Assert.Equal("gemini-flash", Meta(c).DefaultModelId);
        Assert.Contains("generativelanguage.googleapis.com", Meta(c).ProviderUri!.ToString());
    }

    [Fact]
    public void OpenAI_without_key_is_rejected() =>
        Assert.Throws<ArgumentException>(() => ChatClientFactory.Create(new ProviderOptions { Type = "openai", Model = "gpt-x" }));

    [Fact]
    public void Bedrock_client_is_created_without_calling_aws()
    {
        // Constructing the client is free and offline; only calling it costs money.
        using var c = ChatClientFactory.Create(new ProviderOptions { Type = "bedrock", Region = "us-east-1", Model = "amazon.nova-micro-v1:0" });
        Assert.Equal("amazon.nova-micro-v1:0", Meta(c).DefaultModelId);
    }

    [Fact]
    public void Missing_model_is_rejected() =>
        Assert.Throws<ArgumentException>(() => ChatClientFactory.Create(new ProviderOptions { Type = "ollama", Model = "" }));

    [Fact]
    public void Unknown_type_is_rejected() =>
        Assert.Throws<NotSupportedException>(() => ChatClientFactory.Create(new ProviderOptions { Type = "carrier-pigeon", Model = "x" }));
}
