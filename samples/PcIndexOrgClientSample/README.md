# PC Index portal client sample

Interactive Spectre.Console application for the Polar Cap South (PCS) quick-look index from [pcindex.org](https://pcindex.org/).

```bash
cd samples/PcIndexOrgClientSample
dotnet run
```

The menu requests PCS for today, yesterday, the last 24 hours across midnight UTC, or an entered range of UTC days.
Edit `appsettings.json` to configure the portal server and optional proxy.

Quick-look files are retained for roughly 30 days. Days outside the archive or not yet published are reported as having no data.

See the [package README](../../src/PcIndexOrgClient/README.md) for configuration, data semantics and usage rules.
