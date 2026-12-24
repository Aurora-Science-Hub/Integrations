using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using AuroraScienceHub.Integrations.PcIndexOrgClient.PcsIndex.Responses;

namespace AuroraScienceHub.Integrations.PcIndexOrgClient.PcsIndex.Extensions;

// PCS quick-look CSV data example:
// date,pcs
// 2026-12-23 00:00:00.000,0.31
// 2026-12-23 16:00:00.000,NaN
internal static class PcsIndexCsvParser
{
    private const string DateTimeFormat = "yyyy-MM-dd HH:mm:ss.fff";
    private const char Separator = ',';
    private const float MissingValue = 99999f;

    public static IReadOnlyList<PcsIndexRecord> Parse(string text)
    {
        var records = new List<PcsIndexRecord>();

        foreach (var line in text.AsSpan().EnumerateLines())
        {
            if (TryParseLine(line, out var record))
            {
                records.Add(record);
            }
        }

        return records;
    }

    private static bool TryParseLine(ReadOnlySpan<char> line, [NotNullWhen(true)] out PcsIndexRecord? record)
    {
        record = null;

        var separatorIndex = line.IndexOf(Separator);
        if (separatorIndex < 0)
        {
            return false;
        }

        // Header line and malformed rows are skipped by the failed date parsing
        if (!DateTime.TryParseExact(
                line[..separatorIndex].Trim(),
                DateTimeFormat,
                CultureInfo.InvariantCulture,
                DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal,
                out var dateTime))
        {
            return false;
        }

        // Provisional files end each row with a trailing separator, so only the second field is taken
        var valueField = line[(separatorIndex + 1)..];
        var nextSeparatorIndex = valueField.IndexOf(Separator);
        if (nextSeparatorIndex >= 0)
        {
            valueField = valueField[..nextSeparatorIndex];
        }

        if (!float.TryParse(valueField.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var value))
        {
            return false;
        }

        // Missing values are published as NaN in CSV and 99999.00 in the text format
        record = new PcsIndexRecord(dateTime, float.IsNaN(value) || value == MissingValue ? null : value);
        return true;
    }
}
