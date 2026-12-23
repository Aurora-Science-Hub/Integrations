namespace AuroraScienceHub.Integrations.PcIndexOrgClient;

/// <summary>
/// Configuration for pcindex.org clients
/// </summary>
public sealed class PcIndexOrgClientOptions
{
    /// <summary>
    /// Configuration section name
    /// </summary>
    public const string OptionKey = "PcIndexOrg";

    /// <summary>
    /// pcindex.org server URL
    /// </summary>
    public Uri? ServerUrl { get; set; }

    /// <summary>
    /// Whether requests use the proxy configured in the Proxy section
    /// </summary>
    public bool UseProxy { get; set; }

    /// <summary>
    /// Required server URL
    /// </summary>
    /// <exception cref="ArgumentNullException">ServerUrl is not configured</exception>
    public Uri RequiredServerUrl => ServerUrl ?? throw new ArgumentNullException(
        nameof(ServerUrl), $"Configuration value '{OptionKey}:{nameof(ServerUrl)}' is not set.");
}
