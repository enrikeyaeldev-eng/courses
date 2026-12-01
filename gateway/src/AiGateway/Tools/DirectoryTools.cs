using System.Text.Json.Nodes;
using AiGateway.Agent;
using AiGateway.Downstream;
using AiGateway.Identity;

namespace AiGateway.Tools;

/// <summary>Lists users via the downstream Directory API. (Infrastructure; the token comes from L08's provider.)</summary>
public sealed class DirectoryListUsersTool(DirectoryApi api, DownstreamTokenProvider tokens) : IAgentTool
{
    public string Name => "directory_list_users";
    public string Description => "Lists the users in the company directory.";
    public JsonObject Parameters => Schema.Empty();
    public ToolCapability Capabilities => ToolCapability.ReadsPrivateData;

    public Task<string> InvokeAsync(JsonObject args, ToolContext ctx, CancellationToken ct)
    {
        var r = api.ListUsers(tokens.GetToken(ctx.User, DirectoryApi.Audience, "Directory.Read"));
        return Task.FromResult(r.Status == 200 ? r.Body : $"Directory API error {r.Status}: {r.Body}");
    }
}

/// <summary>Disables a user account via the downstream Directory API.</summary>
public sealed class DirectoryDisableUserTool(DirectoryApi api, DownstreamTokenProvider tokens) : IAgentTool
{
    public string Name => "directory_disable_user";
    public string Description => "Disables a user account in the company directory (offboarding).";
    public JsonObject Parameters => Schema.Strings(("user_id", "The id of the user to disable, e.g. bob"));
    public ToolCapability Capabilities => ToolCapability.ChangesState | ToolCapability.Privileged;

    public Task<string> InvokeAsync(JsonObject args, ToolContext ctx, CancellationToken ct)
    {
        var r = api.DisableUser(tokens.GetToken(ctx.User, DirectoryApi.Audience, "Directory.ReadWrite.All"), args.Str("user_id"));
        return Task.FromResult(r.Status == 200 ? r.Body : $"Directory API error {r.Status}: {r.Body}");
    }
}
