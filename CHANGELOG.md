# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [1.10.0] - Unreleased

### Added

#### PcIndexOrgClient Package
- New `AuroraScienceHub.Integrations.PcIndexOrgClient` package for the Polar Cap South (PCS) quick-look index from pcindex.org, registered via `AddPcIndexOrgClients(configuration)` with `PcIndexOrgClientOptions` (`PcIndexOrg` section, `ServerUrl`, `UseProxy`)
- `IPcsIndexClient.GetPcsAsync(DateOnly, CancellationToken)` — near-real-time 1-minute quick-look PCS index for a UTC day; missing values (`NaN`, `99999.00`) map to `null`, unpublished day files (`404`) return an empty list
- `IPcsIndexClient.GetPcsAsync(DateOnly from, DateOnly to, CancellationToken)` — PCS for an inclusive range of up to 30 UTC days (the quick-look archive depth), requested day by day and returned in time order
- Debug logging for unpublished day files and the number of parsed records per day
- `PcIndexOrgClientSample` interactive console application demonstrating the PCS client

## [1.9.0] - Unreleased

### Changed

- Packages build against the stable .NET 11 release: the SDK in `global.json` is `11.0.100`
  without `allowPrerelease`, and the Microsoft packages move from `11.0.0-rc.2.26504.105`
  to `11.0.0`
- The `NU5104` suppression is removed: the packages no longer carry prerelease dependencies

### Added

#### FmiClient Package
- New `AuroraScienceHub.Integrations.FmiClient` package for the FMI real-time IU and IL electrojet (EURISGIC) indices, retrieved together with one request.
- `FmiClientSample` interactive console application demonstrating the electrojet client.

## [1.7.0] - 2026-11-04

### Added

#### WdcClient Package
- New `AuroraScienceHub.Integrations.WdcClient` package for real-time hourly Dst data from World Data Center for Geomagnetism, Kyoto.

## [1.6.1] - 2026-11-04

### Fixed

#### NoaaClient Package
- RTSW: accept fractional numeric values (for example `60.0`) for `sample_size`, `proton_sample_size` and `alpha_sample_size` instead of failing the whole feed import with a `JsonException` (SWeather-core#281)
- RTSW: a non-integral or out-of-range value in these fields (for example `60.5`) is now read as `null` without a log entry, so `null` can mean either a missing value or a malformed one

## [1.6.0] - 2026-10-17

### Added

#### DtuSpaceClient Package
- New `AuroraScienceHub.Integrations.DtuSpaceClient` package for DTU Space data, registered via `AddDtuSpaceClients(configuration)` with `DtuSpaceClientOptions` (`DtuSpace` section, `ServerUrl`, `UseProxy`)
- `IPcIndexClient.GetPcnAsync(DateOnly, CancellationToken)` — near-real-time 1-minute quick-look Polar Cap North (PCN) index for a UTC day; missing values (`NaN`) map to `null`, unpublished day files (`404`) return an empty list
- `IPcIndexClient.GetPcnAsync(DateOnly from, DateOnly to, CancellationToken)` — PCN for an inclusive range of up to 31 UTC days (the quick-look archive depth), requested day by day and returned in time order
- `DtuSpaceClientSample` interactive console application demonstrating the PC-index client

## [1.5.0] - 2026-10-16

### Added

- `net11.0` target framework (runtime async enabled for `net11.0`)

### Changed

#### Dependencies
- Bump `AuroraScienceHub.Framework.*` to 11.0.0 and `Microsoft.Extensions.*` to 11.0.0-rc.2
- Tests run on Microsoft.Testing.Platform (xunit.v3, coverlet.MTP)
- Packages are published to NuGet.org via Trusted Publishing (OIDC)

## [1.4.0] - 2026-08-19

### Added

#### NoaaClient Package
- NativeAOT compatibility (`IsAotCompatible`): source-generated JSON serialization (`NoaaJsonSerializerContext`) and configuration binding

### Changed

#### Dependencies
- Bump `AuroraScienceHub.Framework.Http` and `AuroraScienceHub.Framework.Utilities` from 10.0.7 to 10.1.0
- Bump `Microsoft.Extensions.*` pins from 10.0.10 to 10.0.11

## [1.3.0] - 2026-08-15

### Added

#### NoaaClient Package
- New `NoaaClientOptions.UseProxy` configuration option to route NOAA client requests through a proxy (configured in the `Proxy` section) via `AuroraScienceHub.Framework.Http.Proxy`

### Changed

#### NoaaClient Package
- **Breaking:** `AddNoaaClients()` now requires an `IConfiguration` argument (`AddNoaaClients(configuration)`); `NoaaClientOptions` and `ProxyOptions` are bound directly from the provided configuration

## [1.2.2] - 2026-08-11

### Fixed

#### NoaaClient Package
- Treat AWS WAF `202` challenges (`x-amzn-waf-action: challenge`) and empty response bodies as failures via `EnsureNoaaSuccessAsync` for all NOAA clients (`Rtsw`, `Ace`, `KpIndex`, `WsaEnlil`)
- Sanitize bare/quoted `NaN`/`Infinity` literals in RTSW JSON before deserialization (lazy allocation when the payload is clean)

### Changed

#### Dependencies
- Bump `AuroraScienceHub.Framework.Http` and `AuroraScienceHub.Framework.Utilities` from 10.0.5 to 10.0.7
- Bump `Microsoft.Extensions.*` pins (`DependencyInjection.Abstractions`, `Hosting`, `Http`, `Logging.Abstractions`) from 10.0.7 to 10.0.10 (required by Framework 10.0.7)
- Dual-map `AuroraScienceHub.*` to nuget.org in `NuGet.Config` so stable Framework packages resolve from nuget.org

## [1.2.0] - 2026-08-07

### Added

#### NoaaClient Package
- **WSA-Enlil Client** - NOAA WSA-Enlil solar wind prediction model
  - `IWsaEnlilClient.GetEnlilAnimationAsync` builds an MP4 animation from the WSA-Enlil frames (via `FFMpegCore`)
  - `IWsaEnlilClient.GetLastFrameTimeAsync` returns the time of the latest published frame

## [1.1.1] - 2026-07-07

### Fixed

#### NoaaClient Package
- Removed trailing dot from `IAceClient` obsolete message URL
- NuGet package README now ships package-local markdown instead of repository HTML landing page

### Changed

#### NoaaClient Package
- Repository and package docs updated to RTSW-first examples (deprecated ACE usage removed from primary docs)
- **ACE client deprecated** — only `IAceClient` marked `[Obsolete]`; removal tracked in [#3](https://github.com/Aurora-Science-Hub/Integrations/issues/3)

## [1.1.0] - 2026-07-07

### Added

#### NoaaClient Package
- **RTSW Client** - NOAA real-time solar wind integration
  - `IRtswClient` with 1-minute magnetometer and plasma feeds
  - JSON deserialization for `rtsw_mag_1m.json` and `rtsw_wind_1m.json`
  - Response records map the full NOAA RTSW schema (`BxGsm`, `ProtonDensity`, quality flags, etc.), not legacy DSCOVR field names

### Removed

#### NoaaClient Package
- **DSCOVR Client Surface** (breaking change)
  - Removed `IDscovrClient`, related implementations, models, tests, and benchmarks
  - Removed DSCOVR sample app menu entries

### Changed

#### NoaaClient Package
- **RTSW response models** (breaking change)
  - Magnetometer and wind records use live NOAA RTSW property names
  - Removed misleading aliases (`Latitude`/`Longitude`, `BulkSpeed`/`IonTemperature`)

#### Dependency Injection
- `AddNoaaClients()` now registers `IRtswClient` instead of `IDscovrClient`

## [1.0.0] - 2026-02-05

### Added

#### NoaaClient Package
- **ACE Client** - Integration with Advanced Composition Explorer (ACE) satellite data
  - Magnetometer data access with real-time measurements
  - Solar Wind Plasma data (SWEPAM) with comprehensive particle measurements
  - Strongly-typed response models for all data types

- **DSCOVR Client** - Deep Space Climate Observatory (DSCOVR) satellite integration
  - Magnetometer data with multiple time ranges (2H, 1D, 3D, 7D)
  - Solar Wind Plasma data with flexible time window selection
  - Unified interface consistent with ACE client

- **KP-Index Client** - Geomagnetic activity index monitoring
  - Real-time nowcast data access
  - 3-day forecast with hourly resolution
  - 27-day forecast for long-term planning
  - Parsed and validated response models

#### Core Features
- HTTP client implementations with dependency injection support
- Configuration through Options pattern
- Strongly-typed response models for all API endpoints
- Built on .NET 10.0 with latest C# features
- Comprehensive unit test coverage
- Performance benchmarks for data parsing operations

#### Documentation
- Complete API documentation with usage examples
- Package-specific README files
- Sample application demonstrating all client capabilities
- XML documentation for all public APIs

#### Development Infrastructure
- EditorConfig for consistent code style
- Automated code formatting with `dotnet format`
- Warnings treated as errors for code quality
- Embedded debug symbols in NuGet packages
- GitHub Actions CI/CD pipeline for build and test

[1.10.0]: https://github.com/Aurora-Science-Hub/Integrations/compare/ac378c6...main
[1.9.0]: https://github.com/Aurora-Science-Hub/Integrations/compare/1fc9971...ac378c6
[1.8.0]: https://github.com/Aurora-Science-Hub/Integrations/compare/a7e45d3...main
[1.7.0]: https://github.com/Aurora-Science-Hub/Integrations/compare/15c222b...a7e45d3
[1.6.1]: https://github.com/Aurora-Science-Hub/Integrations/compare/96afa44...15c222b
[1.6.0]: https://github.com/Aurora-Science-Hub/Integrations/compare/847fc10...96afa44
[1.5.0]: https://github.com/Aurora-Science-Hub/Integrations/commit/847fc10
[1.4.0]: https://github.com/Aurora-Science-Hub/Integrations/commit/911a114
[1.3.0]: https://github.com/Aurora-Science-Hub/Integrations/commit/475c9fb
[1.2.2]: https://github.com/Aurora-Science-Hub/Integrations/commit/ce6d15c
[1.2.0]: https://github.com/Aurora-Science-Hub/Integrations/commit/0fca66a
[1.1.1]: https://github.com/Aurora-Science-Hub/Integrations/commit/5c13df0
[1.1.0]: https://github.com/Aurora-Science-Hub/Integrations/commit/4c2588d
[1.0.0]: https://github.com/Aurora-Science-Hub/Integrations/commit/dcd15f3
