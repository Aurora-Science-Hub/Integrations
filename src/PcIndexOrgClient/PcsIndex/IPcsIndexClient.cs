using AuroraScienceHub.Integrations.PcIndexOrgClient.PcsIndex.Responses;

namespace AuroraScienceHub.Integrations.PcIndexOrgClient.PcsIndex;

/// <summary>
/// pcindex.org Polar Cap (PC) index client
/// </summary>
public interface IPcsIndexClient
{
    /// <summary>
    /// Get 1-minute Polar Cap South (PCS) quick-look index for the specified UTC day
    /// </summary>
    /// <param name="date">UTC day of the data file</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <remarks>
    /// Returns quick-look values from the daily CSV file. The file for the current day is updated every minute;
    /// quick-look files are retained by pcindex.org for roughly the last 30 days.
    /// Missing values are returned as <see langword="null"/>.
    /// Returns an empty list when the file for the day is not published (yet or anymore).
    /// An empty list for a past day inside the archive, or for the current day after its first minutes are published,
    /// points to a problem such as a wrong <see cref="PcIndexOrgClientOptions.ServerUrl"/> or a moved archive;
    /// treat it as missing data and use another source if one is available.
    /// </remarks>
    Task<IReadOnlyList<PcsIndexRecord>> GetPcsAsync(DateOnly date, CancellationToken cancellationToken);

    /// <summary>
    /// Get 1-minute Polar Cap South (PCS) quick-look index for the specified range of UTC days
    /// </summary>
    /// <param name="from">First UTC day of the range (inclusive)</param>
    /// <param name="to">Last UTC day of the range (inclusive)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <remarks>
    /// Returns quick-look values ordered by time, see <see cref="GetPcsAsync(DateOnly, CancellationToken)"/>.
    /// Days whose files are not published are skipped.
    /// Day files are requested sequentially, one request per day.
    /// The range is limited to 30 days, the depth of the quick-look archive.
    /// </remarks>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="from"/> is later than <paramref name="to"/>, or the range is longer than 30 days.
    /// </exception>
    Task<IReadOnlyList<PcsIndexRecord>> GetPcsAsync(DateOnly from, DateOnly to, CancellationToken cancellationToken);
}
