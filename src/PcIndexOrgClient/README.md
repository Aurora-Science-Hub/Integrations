# AuroraScienceHub.Integrations.PcIndexOrgClient

PC Index portal data integration for the Polar Cap South (PCS) index.

## Overview

Provides an HTTP client for the [Polar Cap Magnetic Index](https://pcindex.org/) portal operated by AARI (Russia) and DTU Space (Denmark). The portal publishes the Polar Cap South (PCS) quick-look index based on the Vostok observatory. No authorization is required.

## Installation

```bash
dotnet add package AuroraScienceHub.Integrations.PcIndexOrgClient
```

## Configuration

```json
{
  "PcIndexOrg": {
    "ServerUrl": "https://pcindex.org/",
    "UseProxy": false
  },
  "Proxy": {
    "Address": "http://proxy.example.com:8080",
    "UserName": "",
    "Password": ""
  }
}
```

- **PcIndexOrg:ServerUrl** — pcindex.org base URL (required).
- **PcIndexOrg:UseProxy** — when `true`, client requests are routed through the proxy configured in the `Proxy` section. Default: `false`.
- **Proxy:Address** — proxy server URI (required when `UseProxy` is enabled; startup fails with `InvalidOperationException` if missing).
- **Proxy:UserName** / **Proxy:Password** — optional proxy credentials. When omitted, default credentials are used.

Register clients in DI:

```csharp
builder.Services.AddPcIndexOrgClients(builder.Configuration);
```

## PC-Index Client

1-minute Polar Cap South (PCS) quick-look index (Vostok station, unit mV/m) for a UTC day:

```csharp
var today = DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);
var records = await pcIndexClient.GetPcsAsync(today, cancellationToken);

// Range of UTC days, both ends inclusive (e.g. the last hours across midnight UTC)
var lastDays = await pcIndexClient.GetPcsAsync(today.AddDays(-1), today, cancellationToken);
```

- The data is the near-real-time **quick-look** PCS: the current UTC day file is updated every minute during the day.
- Quick-look files are retained for roughly the last 30 days.
- Missing values (`NaN` in CSV, `99999.00` in the text format) are returned as `null`.
- An empty list is returned when the day file is not published (shortly after 00:00 UTC or for dates outside the quick-look archive).
- The range overload requests day files sequentially (one request per day), skips unpublished days and returns records in time order. The range is limited to 30 days (the quick-look archive depth); `from` later than `to` or a longer range throws `ArgumentOutOfRangeException`.
- An empty list for a past day inside the archive, or for the current day after its first minutes are published, usually means a configuration or server problem (e.g. a wrong `ServerUrl`); treat it as missing data and use another source if you have one.

Data license: [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/).
