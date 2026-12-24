using System.Globalization;
using System.Net;
using AuroraScienceHub.Framework.Http;
using AuroraScienceHub.Integrations.PcIndexOrgClient.PcsIndex.Extensions;
using AuroraScienceHub.Integrations.PcIndexOrgClient.PcsIndex.Responses;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace AuroraScienceHub.Integrations.PcIndexOrgClient.PcsIndex;

/// <inheritdoc />
internal sealed class PcsIndexClient : IPcsIndexClient
{
    private const string PcsQuickLookPath = "pcs/PCS_quicklook/";

    // pcindex.org retains quick-look files for 30 days, longer ranges would mostly request missing files
    private const int MaxRangeDays = 30;

    private readonly HttpClient _httpClient;
    private readonly ILogger<PcsIndexClient> _logger;
    private readonly Uri _baseUrl;

    public PcsIndexClient(
        HttpClient httpClient,
        IOptions<PcIndexOrgClientOptions> options,
        ILogger<PcsIndexClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
        _baseUrl = options.Value.RequiredServerUrl;
    }

    public async Task<IReadOnlyList<PcsIndexRecord>> GetPcsAsync(DateOnly date, CancellationToken cancellationToken)
    {
        var fileName = string.Create(CultureInfo.InvariantCulture, $"pcs{date:yyyyMMdd}q.csv");
        var url = new Uri(_baseUrl, PcsQuickLookPath + fileName);

        using var response = await _httpClient.GetAsync(url, cancellationToken).ConfigureAwait(false);

        // The day file is absent before its first minutes are published and after it leaves the quick-look archive
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            _logger.LogDebug("PCS quick-look file for {Date} is not published", date);
            return [];
        }

        await response.EnsureSuccess().ConfigureAwait(false);
        var text = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
        var records = PcsIndexCsvParser.Parse(text);
        _logger.LogDebug("Parsed {Count} PCS quick-look records for {Date}", records.Count, date);

        return records;
    }

    public async Task<IReadOnlyList<PcsIndexRecord>> GetPcsAsync(DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThan(from, to);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(to.DayNumber - from.DayNumber + 1, MaxRangeDays, nameof(to));

        var records = new List<PcsIndexRecord>();
        for (var dayNumber = from.DayNumber; dayNumber <= to.DayNumber; dayNumber++)
        {
            var date = DateOnly.FromDayNumber(dayNumber);
            records.AddRange(await GetPcsAsync(date, cancellationToken).ConfigureAwait(false));
        }

        return records;
    }
}
