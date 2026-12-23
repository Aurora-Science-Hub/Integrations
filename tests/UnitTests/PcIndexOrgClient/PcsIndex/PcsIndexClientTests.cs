using System.Net;
using AuroraScienceHub.Integrations.PcIndexOrgClient;
using AuroraScienceHub.Integrations.PcIndexOrgClient.PcsIndex;
using AuroraScienceHub.Integrations.PcIndexOrgClient.PcsIndex.Responses;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Shouldly;

namespace AuroraScienceHub.Integrations.UnitTests.PcIndexOrgClient.PcsIndex;

/// <summary>
/// Unit tests for <see cref="PcsIndexClient"/>.
/// </summary>
public sealed class PcsIndexClientTests
{
    private static readonly Uri BaseUrl = new("https://pcindex.test/");

    [Fact(DisplayName = "GetPcs requests the quick-look CSV file for the specified day")]
    public async Task GetPcsAsync_WhenCalled_RequestsQuickLookDayFile()
    {
        // Arrange
        var handler = new TestHttpMessageHandler(CreateResponse(HttpStatusCode.OK, "date,pcs\n"));
        var sut = CreateSut(handler);

        // Act
        await sut.GetPcsAsync(new DateOnly(2026, 12, 23), TestContext.Current.CancellationToken);

        // Assert
        handler.RequestUris.ShouldBe([new Uri("https://pcindex.test/pcs/PCS_quicklook/pcs20261223q.csv")]);
    }

    [Fact(DisplayName = "GetPcs returns parsed records for successful response")]
    public async Task GetPcsAsync_WhenSuccess_ReturnsRecords()
    {
        // Arrange
        const string csv = "date,pcs\n2026-12-23 00:00:00.000,0.31\n2026-12-23 00:01:00.000,NaN\n";
        var sut = CreateSut(new TestHttpMessageHandler(CreateResponse(HttpStatusCode.OK, csv)));

        // Act
        var records = await sut.GetPcsAsync(new DateOnly(2026, 12, 23), TestContext.Current.CancellationToken);

        // Assert
        records.ShouldBe([
            new PcsIndexRecord(new DateTime(2026, 12, 23, 0, 0, 0, DateTimeKind.Utc), 0.31f),
            new PcsIndexRecord(new DateTime(2026, 12, 23, 0, 1, 0, DateTimeKind.Utc), null),
        ]);
    }

    [Fact(DisplayName = "GetPcs returns an empty list when the day file is not published")]
    public async Task GetPcsAsync_WhenNotFound_ReturnsEmpty()
    {
        // Arrange
        var sut = CreateSut(new TestHttpMessageHandler(CreateResponse(HttpStatusCode.NotFound, "Not Found")));

        // Act
        var records = await sut.GetPcsAsync(new DateOnly(2026, 12, 23), TestContext.Current.CancellationToken);

        // Assert
        records.ShouldBeEmpty();
    }

    [Fact(DisplayName = "GetPcs returns an empty list for an empty body")]
    public async Task GetPcsAsync_WhenEmptyBody_ReturnsEmpty()
    {
        // Arrange
        var sut = CreateSut(new TestHttpMessageHandler(CreateResponse(HttpStatusCode.OK, string.Empty)));

        // Act
        var records = await sut.GetPcsAsync(new DateOnly(2026, 12, 23), TestContext.Current.CancellationToken);

        // Assert
        records.ShouldBeEmpty();
    }

    [Fact(DisplayName = "GetPcs throws on server error")]
    public async Task GetPcsAsync_WhenServerError_ThrowsHttpRequestException()
    {
        // Arrange
        var sut = CreateSut(new TestHttpMessageHandler(CreateResponse(HttpStatusCode.InternalServerError, "error")));

        // Act
        var exception = await Should.ThrowAsync<HttpRequestException>(
            async () => await sut.GetPcsAsync(new DateOnly(2026, 12, 23), TestContext.Current.CancellationToken));

        // Assert
        exception.StatusCode.ShouldBe(HttpStatusCode.InternalServerError);
    }

    [Fact(DisplayName = "GetPcs for a range requests every day file and returns records in time order")]
    public async Task GetPcsAsync_WhenRange_ReturnsRecordsOfAllDaysInOrder()
    {
        // Arrange
        var handler = new TestHttpMessageHandler(uri => uri.AbsolutePath switch
        {
            var path when path.EndsWith("pcs20261222q.csv", StringComparison.Ordinal)
                => CreateResponse(HttpStatusCode.OK, "date,pcs\n2026-12-22 23:59:00.000,0.20\n"),
            var path when path.EndsWith("pcs20261223q.csv", StringComparison.Ordinal)
                => CreateResponse(HttpStatusCode.OK, "date,pcs\n2026-12-23 00:00:00.000,0.31\n"),
            _ => CreateResponse(HttpStatusCode.NotFound, "Not Found"),
        });
        var sut = CreateSut(handler);

        // Act
        var records = await sut.GetPcsAsync(
            new DateOnly(2026, 12, 22),
            new DateOnly(2026, 12, 24),
            TestContext.Current.CancellationToken);

        // Assert
        handler.RequestUris.Select(uri => uri.Segments[^1]).ShouldBe([
            "pcs20261222q.csv",
            "pcs20261223q.csv",
            "pcs20261224q.csv",
        ]);
        records.Select(record => record.DateTime).ShouldBe([
            new DateTime(2026, 12, 22, 23, 59, 0, DateTimeKind.Utc),
            new DateTime(2026, 12, 23, 0, 0, 0, DateTimeKind.Utc),
        ]);
    }

    [Fact(DisplayName = "GetPcs for a single-day range requests only that day file")]
    public async Task GetPcsAsync_WhenRangeOfOneDay_RequestsSingleFile()
    {
        // Arrange
        var handler = new TestHttpMessageHandler(CreateResponse(HttpStatusCode.OK, "date,pcs\n"));
        var sut = CreateSut(handler);
        var date = new DateOnly(2026, 12, 23);

        // Act
        await sut.GetPcsAsync(date, date, TestContext.Current.CancellationToken);

        // Assert
        handler.RequestUris.Count.ShouldBe(1);
    }

    [Fact(DisplayName = "GetPcs for a range throws when the start day is later than the end day")]
    public async Task GetPcsAsync_WhenFromIsLaterThanTo_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        var handler = new TestHttpMessageHandler(CreateResponse(HttpStatusCode.OK, "date,pcs\n"));
        var sut = CreateSut(handler);

        // Act
        await Should.ThrowAsync<ArgumentOutOfRangeException>(
            async () => await sut.GetPcsAsync(
                new DateOnly(2026, 12, 23),
                new DateOnly(2026, 12, 22),
                TestContext.Current.CancellationToken));

        // Assert
        handler.RequestUris.ShouldBeEmpty();
    }

    [Fact(DisplayName = "GetPcs for a range of the archive depth requests a file per day")]
    public async Task GetPcsAsync_WhenRangeOfMaxLength_RequestsFilePerDay()
    {
        // Arrange
        var handler = new TestHttpMessageHandler(_ => CreateResponse(HttpStatusCode.NotFound, string.Empty));
        var sut = CreateSut(handler);
        var to = new DateOnly(2026, 12, 23);

        // Act
        await sut.GetPcsAsync(to.AddDays(-29), to, TestContext.Current.CancellationToken);

        // Assert
        handler.RequestUris.Count.ShouldBe(30);
    }

    [Fact(DisplayName = "GetPcs for a range throws when the range is longer than the archive depth")]
    public async Task GetPcsAsync_WhenRangeIsLongerThanMaxLength_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        var handler = new TestHttpMessageHandler(_ => CreateResponse(HttpStatusCode.NotFound, string.Empty));
        var sut = CreateSut(handler);
        var to = new DateOnly(2026, 12, 23);

        // Act
        await Should.ThrowAsync<ArgumentOutOfRangeException>(
            async () => await sut.GetPcsAsync(to.AddDays(-30), to, TestContext.Current.CancellationToken));

        // Assert
        handler.RequestUris.ShouldBeEmpty();
    }

    [Fact(DisplayName = "GetPcs for a range ending on the last representable day does not overflow")]
    public async Task GetPcsAsync_WhenRangeEndsOnMaxValue_RequestsSingleFile()
    {
        // Arrange
        var handler = new TestHttpMessageHandler(_ => CreateResponse(HttpStatusCode.NotFound, string.Empty));
        var sut = CreateSut(handler);

        // Act
        var result = await sut.GetPcsAsync(DateOnly.MaxValue, DateOnly.MaxValue, TestContext.Current.CancellationToken);

        // Assert
        result.ShouldBeEmpty();
        handler.RequestUris.Count.ShouldBe(1);
    }

    private static IPcsIndexClient CreateSut(TestHttpMessageHandler handler)
    {
        var httpClient = new HttpClient(handler);
        var options = Options.Create(new PcIndexOrgClientOptions { ServerUrl = BaseUrl });
        return new PcsIndexClient(httpClient, options, NullLogger<PcsIndexClient>.Instance);
    }

    private static HttpResponseMessage CreateResponse(HttpStatusCode statusCode, string content)
        => new(statusCode) { Content = new StringContent(content) };

    private sealed class TestHttpMessageHandler : HttpMessageHandler
    {
        private readonly Func<Uri, HttpResponseMessage> _responseFactory;

        public TestHttpMessageHandler(HttpResponseMessage response)
            : this(_ => response)
        {
        }

        public TestHttpMessageHandler(Func<Uri, HttpResponseMessage> responseFactory)
        {
            _responseFactory = responseFactory;
        }

        public List<Uri> RequestUris { get; } = [];

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var requestUri = request.RequestUri!;
            RequestUris.Add(requestUri);
            return Task.FromResult(_responseFactory(requestUri));
        }
    }
}
