using AuroraScienceHub.Integrations.PcIndexOrgClient.PcsIndex.Extensions;
using AuroraScienceHub.Integrations.PcIndexOrgClient.PcsIndex.Responses;
using AuroraScienceHub.Integrations.UnitTests.Utils;
using Shouldly;

namespace AuroraScienceHub.Integrations.UnitTests.PcIndexOrgClient.PcsIndex;

/// <summary>
/// Unit tests for <see cref="PcsIndexCsvParser"/>.
/// </summary>
public sealed class PcsIndexCsvParserTests
{
    [Theory(DisplayName = "PCS CSV parser returns expected records for quick-look payload")]
    [EmbeddedResourceData("AuroraScienceHub.Integrations.UnitTests.PcIndexOrgClient/PcsIndex/Samples/PcsQuickLookSample.csv")]
    public void Parse_WhenQuickLookPayload_ReturnsRecords(string text)
    {
        // Arrange, Act
        var result = PcsIndexCsvParser.Parse(text);

        // Assert
        result.ShouldBe([
            new PcsIndexRecord(new DateTime(2026, 12, 23, 0, 0, 0, DateTimeKind.Utc), 0.31f),
            new PcsIndexRecord(new DateTime(2026, 12, 23, 0, 1, 0, DateTimeKind.Utc), 0.33f),
            new PcsIndexRecord(new DateTime(2026, 12, 23, 0, 2, 0, DateTimeKind.Utc), 0.35f),
            new PcsIndexRecord(new DateTime(2026, 12, 23, 15, 59, 0, DateTimeKind.Utc), 3.25f),
            new PcsIndexRecord(new DateTime(2026, 12, 23, 16, 0, 0, DateTimeKind.Utc), null),
            new PcsIndexRecord(new DateTime(2026, 12, 23, 16, 1, 0, DateTimeKind.Utc), null),
        ]);
    }

    [Fact(DisplayName = "PCS CSV parser returns UTC date times")]
    public void Parse_WhenValidRow_ReturnsUtcDateTime()
    {
        // Arrange
        const string text = "2026-12-23 03:32:00.000,-0.29";

        // Act
        var result = PcsIndexCsvParser.Parse(text);

        // Assert
        var record = result.ShouldHaveSingleItem();
        record.DateTime.Kind.ShouldBe(DateTimeKind.Utc);
        record.DateTime.ShouldBe(new DateTime(2026, 12, 23, 3, 32, 0, DateTimeKind.Utc));
        record.Value.ShouldBe(-0.29f);
    }

    [Fact(DisplayName = "PCS CSV parser treats 99999.00 as a missing value")]
    public void Parse_WhenTextFormatMissingValue_ReturnsNull()
    {
        // Arrange
        const string text = "2026-12-23 00:00:00.000,99999.00";

        // Act
        var result = PcsIndexCsvParser.Parse(text);

        // Assert
        result.ShouldHaveSingleItem().Value.ShouldBeNull();
    }

    [Fact(DisplayName = "PCS CSV parser tolerates trailing separators and CRLF line endings")]
    public void Parse_WhenTrailingSeparatorAndCrLf_ReturnsRecords()
    {
        // Arrange
        const string text = "date,pcs,\r\n2026-12-23 00:00:00.000,0.31,\r\n2026-12-23 00:01:00.000,0.33,\r\n";

        // Act
        var result = PcsIndexCsvParser.Parse(text);

        // Assert
        result.ShouldBe([
            new PcsIndexRecord(new DateTime(2026, 12, 23, 0, 0, 0, DateTimeKind.Utc), 0.31f),
            new PcsIndexRecord(new DateTime(2026, 12, 23, 0, 1, 0, DateTimeKind.Utc), 0.33f),
        ]);
    }

    [Fact(DisplayName = "PCS CSV parser skips malformed rows")]
    public void Parse_WhenMalformedRows_SkipsThem()
    {
        // Arrange
        const string text = """
            date,pcs

            garbage
            2026-12-23 00:00:00.000,
            2026-12-23,0.10
            2026-12-23 00:01:00.000,abc
            2026-12-23 00:02:00.000,0.15
            """;

        // Act
        var result = PcsIndexCsvParser.Parse(text);

        // Assert
        result.ShouldBe([
            new PcsIndexRecord(new DateTime(2026, 12, 23, 0, 2, 0, DateTimeKind.Utc), 0.15f),
        ]);
    }
}
