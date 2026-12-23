using System.Net;
using System.Reflection;
using AuroraScienceHub.Integrations.PcIndexOrgClient;
using AuroraScienceHub.Integrations.PcIndexOrgClient.PcsIndex;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http;
using Microsoft.Extensions.Options;
using Shouldly;

namespace AuroraScienceHub.Integrations.UnitTests.PcIndexOrgClient;

/// <summary>
/// Tests for <see cref="ServiceCollectionExtensions"/> proxy configuration.
/// </summary>
public sealed class ServiceCollectionExtensionsTests
{
    private static readonly Uri ProxyAddress = new("http://proxy.example.com:8080");

    [Fact(DisplayName = "pcindex.org clients do not use a custom proxy when UseProxy is not enabled")]
    public void AddPcIndexOrgClients_WhenUseProxyDisabled_ConfiguresClientWithoutProxy()
    {
        // Arrange / Act
        var (_, proxy) = CreatePrimaryHandlerProxy(CreateConfiguration(useProxy: false), typeof(IPcsIndexClient));

        // Assert
        proxy.ShouldBeNull();
    }

    [Fact(DisplayName = "pcindex.org clients route through the configured proxy when UseProxy is enabled")]
    public void AddPcIndexOrgClients_WhenUseProxyEnabled_ConfiguresProxyAddress()
    {
        // Arrange / Act
        var (useProxy, proxy) = CreatePrimaryHandlerProxy(
            CreateConfiguration(useProxy: true, address: ProxyAddress),
            typeof(IPcsIndexClient));

        // Assert
        useProxy.ShouldBeTrue();
        var webProxy = proxy.ShouldBeOfType<WebProxy>();
        webProxy.Address.ShouldBe(ProxyAddress);
    }

    [Fact(DisplayName = "pcindex.org clients apply proxy credentials when configured")]
    public void AddPcIndexOrgClients_WhenProxyCredentialsConfigured_AppliesCredentials()
    {
        // Arrange / Act
        var (_, proxy) = CreatePrimaryHandlerProxy(
            CreateConfiguration(useProxy: true, address: ProxyAddress, userName: "user", password: "pass"),
            typeof(IPcsIndexClient));

        // Assert
        var webProxy = proxy.ShouldBeOfType<WebProxy>();
        var credentials = webProxy.Credentials.ShouldBeOfType<NetworkCredential>();
        credentials.UserName.ShouldBe("user");
        credentials.Password.ShouldBe("pass");
        webProxy.UseDefaultCredentials.ShouldBeFalse();
    }

    [Fact(DisplayName = "pcindex.org clients fail fast when UseProxy is enabled but the proxy address is missing")]
    public void AddPcIndexOrgClients_WhenUseProxyEnabledWithoutAddress_ThrowsInvalidOperationException()
    {
        // Arrange / Act
        var exception = Should.Throw<InvalidOperationException>(
            () => CreatePrimaryHandlerProxy(CreateConfiguration(useProxy: true), typeof(IPcsIndexClient)));

        // Assert
        exception.Message.ShouldContain("Proxy");
    }

    [Fact(DisplayName = "pcindex.org clients fail options validation when ServerUrl is missing")]
    public void AddPcIndexOrgClients_WhenServerUrlMissing_ThrowsOptionsValidationException()
    {
        // Arrange
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                [$"{PcIndexOrgClientOptions.OptionKey}:UseProxy"] = "false",
            })
            .Build();
        var services = new ServiceCollection();
        services.AddPcIndexOrgClients(configuration);
        using var provider = services.BuildServiceProvider();

        // Act
        var exception = Should.Throw<OptionsValidationException>(
            () => provider.GetRequiredService<IOptions<PcIndexOrgClientOptions>>().Value);

        // Assert
        exception.Message.ShouldContain("PcIndexOrg:ServerUrl");
    }

    [Fact(DisplayName = "pcindex.org clients fail options validation when ServerUrl is not absolute")]
    public void AddPcIndexOrgClients_WhenServerUrlIsRelative_ThrowsOptionsValidationException()
    {
        // Arrange
        var configuration = CreateConfiguration(useProxy: false, serverUrl: "pcindex.test");
        var services = new ServiceCollection();
        services.AddPcIndexOrgClients(configuration);
        using var provider = services.BuildServiceProvider();

        // Act
        var exception = Should.Throw<OptionsValidationException>(
            () => provider.GetRequiredService<IOptions<PcIndexOrgClientOptions>>().Value);

        // Assert
        exception.Message.ShouldContain("PcIndexOrg:ServerUrl");
    }

    private static (bool UseProxy, IWebProxy? Proxy) CreatePrimaryHandlerProxy(
        IConfiguration configuration,
        Type clientType)
    {
        var services = new ServiceCollection();
        services.AddPcIndexOrgClients(configuration);

        using var provider = services.BuildServiceProvider();

        var handlerFactory = provider.GetRequiredService<IHttpMessageHandlerFactory>();
        var handler = handlerFactory.CreateHandler(clientType.Name);
        var primaryHandler = UnwrapPrimaryHandler(handler);

        return primaryHandler switch
        {
            HttpClientHandler httpClientHandler => (httpClientHandler.UseProxy, httpClientHandler.Proxy),
            SocketsHttpHandler socketsHandler => (socketsHandler.UseProxy, socketsHandler.Proxy),
            _ => throw new InvalidOperationException(
                $"Unexpected primary handler type {primaryHandler.GetType().Name}."),
        };
    }

    private static HttpMessageHandler UnwrapPrimaryHandler(HttpMessageHandler handler)
    {
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

        while (true)
        {
            if (handler is HttpClientHandler or SocketsHttpHandler)
            {
                return handler;
            }

            var innerHandlerProperty = handler.GetType().GetProperty("InnerHandler", flags)
                                       ?? throw new InvalidOperationException(
                                           $"Cannot unwrap message handler of type {handler.GetType().Name}.");

            handler = (HttpMessageHandler)innerHandlerProperty.GetValue(handler)!;
        }
    }

    private static IConfiguration CreateConfiguration(
        bool useProxy,
        Uri? address = null,
        string? userName = null,
        string? password = null,
        string serverUrl = "https://pcindex.test/")
    {
        var data = new Dictionary<string, string?>
        {
            [$"{PcIndexOrgClientOptions.OptionKey}:ServerUrl"] = serverUrl,
            [$"{PcIndexOrgClientOptions.OptionKey}:UseProxy"] = useProxy.ToString(),
        };

        if (address is not null)
        {
            data["Proxy:Address"] = address.ToString();
        }

        if (userName is not null)
        {
            data["Proxy:UserName"] = userName;
        }

        if (password is not null)
        {
            data["Proxy:Password"] = password;
        }

        return new ConfigurationBuilder()
            .AddInMemoryCollection(data)
            .Build();
    }
}
