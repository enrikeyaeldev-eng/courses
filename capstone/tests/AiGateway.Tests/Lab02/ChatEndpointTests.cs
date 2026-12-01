using System.Net;
using System.Net.Http.Json;
using AiGateway.Chat;
using AiGateway.Llm;

namespace AiGateway.Tests.Lab02;

[Trait("Lab", "02"), Trait("Step", "02.3")]
public class ChatMappingTests
{
    [Fact]
    public void Maps_roles_case_insensitively()
    {
        var msgs = ChatMapping.ToChatMessages([new("SYSTEM", "be brief"), new("user", "hi"), new("Assistant", "hello"), new("user", "bye")]);
        Assert.Equal([ChatRole.System, ChatRole.User, ChatRole.Assistant, ChatRole.User], msgs.Select(m => m.Role));
        Assert.Equal("be brief", msgs[0].Text);
    }

    [Theory]
    [InlineData("tool")]
    [InlineData("admin")]
    public void Rejects_other_roles(string role) =>
        Assert.Throws<InvalidChatRequestException>(() => ChatMapping.ToChatMessages([new(role, "x"), new("user", "hi")]));

    [Fact]
    public void Rejects_empty_conversation_and_non_user_last_message()
    {
        Assert.Throws<InvalidChatRequestException>(() => ChatMapping.ToChatMessages([]));
        Assert.Throws<InvalidChatRequestException>(() => ChatMapping.ToChatMessages([new("user", "hi"), new("assistant", "hello")]));
    }

    [Fact]
    public void Options_copy_temperature_and_max_tokens()
    {
        var o = ChatMapping.ToChatOptions(new ChatRequestDto { Temperature = 0.2f, MaxTokens = 50 });
        Assert.Equal(0.2f, o.Temperature);
        Assert.Equal(50, o.MaxOutputTokens);
    }

    [Fact]
    public void Response_dto_has_text_usage_cost_and_finish_reason()
    {
        var costs = new CostCalculator(new Dictionary<string, ModelPrice> { ["m"] = new() { InputPerMillion = 1_000_000m, OutputPerMillion = 2_000_000m } });
        var response = new ChatResponse(new ChatMessage(ChatRole.Assistant, "hola"))
        {
            ModelId = "m", FinishReason = ChatFinishReason.Length,
            Usage = new UsageDetails { InputTokenCount = 3, OutputTokenCount = 2 },
        };
        var dto = ChatMapping.ToResponseDto(response, costs);
        Assert.Equal("hola", dto.Content);
        Assert.Equal("m", dto.Model);
        Assert.Equal("length", dto.FinishReason);
        Assert.Equal(new UsageDto(3, 2, 5, 7m), dto.Usage);
    }
}

[Trait("Lab", "02"), Trait("Step", "02.3")]
public class ChatEndpointTests
{
    [Fact]
    public async Task Post_chat_returns_the_model_answer_and_usage()
    {
        using var factory = new GatewayFactory();
        var fake = new ScriptedChatClient().Then("¡Hola!", input: 12, output: 3);
        factory.Providers["local"] = fake;
        var http = factory.CreateAuthedClient();

        var res = await http.PostAsJsonAsync("/v1/chat", new { messages = new[] { new { role = "user", content = "Hola" } }, temperature = 0.5 });

        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
        var dto = await res.Content.ReadFromJsonAsync<ChatResponseDto>();
        Assert.Equal("¡Hola!", dto!.Content);
        Assert.Equal(15, dto.Usage.TotalTokens);
        Assert.Equal(0.5f, fake.Calls.Single().Options!.Temperature);
    }

    [Fact]
    public async Task Bad_role_is_a_400_not_a_500()
    {
        using var factory = new GatewayFactory();
        factory.Providers["local"] = new ScriptedChatClient("unused");
        var res = await factory.CreateAuthedClient().PostAsJsonAsync("/v1/chat", new { messages = new[] { new { role = "tool", content = "x" } } });
        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
    }

    [Fact]
    public async Task Missing_api_key_is_401()
    {
        using var factory = new GatewayFactory();
        var res = await factory.CreateClient().PostAsJsonAsync("/v1/chat", new { messages = new[] { new { role = "user", content = "x" } } });
        Assert.Equal(HttpStatusCode.Unauthorized, res.StatusCode);
    }

    [Fact]
    public async Task Health_endpoints_need_no_key()
    {
        using var factory = new GatewayFactory();
        var http = factory.CreateClient();
        Assert.Equal(HttpStatusCode.OK, (await http.GetAsync("/health/live")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await http.GetAsync("/health/ready")).StatusCode);
    }
}
