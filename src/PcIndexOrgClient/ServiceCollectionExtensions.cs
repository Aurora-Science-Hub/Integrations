using System.Diagnostics.CodeAnalysis;
using AuroraScienceHub.Framework.Http.Proxy;
using AuroraScienceHub.Integrations.PcIndexOrgClient.PcsIndex;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AuroraScienceHub.Integrations.PcIndexOrgClient;

/// <summary>
/// Registration of pcindex.org clients
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers pcindex.org clients and binds the PcIndexOrg and Proxy configuration sections
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Application configuration</param>
    /// <returns>The service collection</returns>
    public static IServiceCollection AddPcIndexOrgClients(this IServiceCollection services, IConfiguration configuration)
    {
        var pcIndexOrgSection = configuration.GetSection(PcIndexOrgClientOptions.OptionKey);
        services.AddOptions<PcIndexOrgClientOptions>()
            .Bind(pcIndexOrgSection)
            .Validate(
                options => options.ServerUrl is not null && options.ServerUrl.IsAbsoluteUri,
                $"Configuration value '{PcIndexOrgClientOptions.OptionKey}:{nameof(PcIndexOrgClientOptions.ServerUrl)}' must be an absolute URI.")
            .ValidateOnStart();
        services.AddOptions<ProxyOptions>()
            .Bind(configuration.GetSection(ProxyOptions.OptionKey));

        var useProxy = pcIndexOrgSection.GetValue<bool>(nameof(PcIndexOrgClientOptions.UseProxy));
        services.AddPcIndexOrgHttpClient<IPcsIndexClient, PcsIndexClient>(useProxy);

        return services;
    }

    private static void AddPcIndexOrgHttpClient<TClient, [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] TImplementation>(
        this IServiceCollection services,
        bool useProxy)
        where TClient : class
        where TImplementation : class, TClient
    {
        var builder = services.AddHttpClient<TClient, TImplementation>();
        if (useProxy)
        {
            builder.ConfigurePrimaryHttpProxyMessageHandler();
        }
    }
}
