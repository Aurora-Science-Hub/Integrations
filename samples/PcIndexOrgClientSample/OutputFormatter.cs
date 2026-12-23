using AuroraScienceHub.Integrations.PcIndexOrgClient.PcsIndex.Responses;
using Spectre.Console;

namespace AuroraScienceHub.Integrations.Samples.PcIndexOrgClientSample;

/// <summary>
/// Formats pcindex.org data for console output using Spectre.Console
/// </summary>
internal static class OutputFormatter
{
    /// <summary>
    /// Displays PCS index data in table format with a summary
    /// </summary>
    public static void DisplayPcsIndex(string title, IReadOnlyList<PcsIndexRecord> data, int limit)
    {
        if (data.Count == 0)
        {
            AnsiConsole.MarkupLine($"[yellow]{title.EscapeMarkup()}:[/] no data published for the requested period.");
            return;
        }

        var table = new Table()
            .Border(TableBorder.Rounded)
            .Title($"[yellow]{title.EscapeMarkup()}[/] [dim](showing {Math.Min(limit, data.Count)} of {data.Count})[/]")
            .AddColumn("[cyan]DateTime (UTC)[/]")
            .AddColumn("[cyan]PCS (mV/m)[/]");

        foreach (var record in data.TakeLast(limit))
        {
            table.AddRow(
                record.DateTime.ToString("yyyy-MM-dd HH:mm:ss"),
                Format(record.Value));
        }

        AnsiConsole.Write(table);
        DisplaySummary(data);
    }

    private static void DisplaySummary(IReadOnlyList<PcsIndexRecord> data)
    {
        var values = data.Where(record => record.Value.HasValue).Select(record => record.Value!.Value).ToList();
        var missingCount = data.Count - values.Count;

        var summary = values.Count == 0
            ? "[dim]all values are missing[/]"
            : $"min [cyan]{values.Min():F2}[/] | max [cyan]{values.Max():F2}[/] | latest [cyan]{Format(data.LastOrDefault(record => record.Value.HasValue)?.Value)}[/]";

        AnsiConsole.MarkupLine(
            $"[dim]Period:[/] {data[0].DateTime:yyyy-MM-dd HH:mm} – {data[^1].DateTime:yyyy-MM-dd HH:mm} UTC | {summary} | missing [cyan]{missingCount}[/]");
    }

    private static string Format(float? value) => value?.ToString("F2") ?? "[dim]N/A[/]";
}
