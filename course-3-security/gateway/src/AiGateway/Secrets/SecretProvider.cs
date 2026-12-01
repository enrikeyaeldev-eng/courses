namespace AiGateway.Secrets;

/// <summary>Where the gateway gets secrets from. (Infrastructure; the L08 lab changes where the VALUES live.)</summary>
public interface ISecretProvider
{
    string? Get(string name);
}

/// <summary>
/// Reads secrets through .NET configuration. Configuration is layered: appsettings.json → appsettings.{Env}.json
/// → user-secrets (Development only) → environment variables → (in production) Azure Key Vault via
/// builder.Configuration.AddAzureKeyVault(...) with a managed identity. See labs/L08-identity-secrets/README.md.
/// The weakness in the starting point is not this class — it is that the values are committed in appsettings.json.
/// </summary>
public sealed class ConfigurationSecretProvider(IConfiguration config) : ISecretProvider
{
    public string? Get(string name)
    {
        var v = config[name];
        return string.IsNullOrWhiteSpace(v) ? null : v;
    }
}
