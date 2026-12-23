<h1 align="center">
    <br>
    <picture>
      <source media="(prefers-color-scheme: dark)" srcset="docs/logo/In_white.png">
      <source media="(prefers-color-scheme: light)" srcset="docs/logo/In_black.png">
      <img src="docs/logo/In_black.png" alt="Aurora Science Hub Integrations" style="width:400px;">
    </picture>
    <br>
    Aurora Science Hub Integrations
    <br>
</h1>
<div align="center">
    External data source integrations for space weather monitoring applications.
    <br><br>

[![NuGet Version](https://img.shields.io/nuget/v/AuroraScienceHub.Integrations.NoaaClient?logo=nuget&label=NuGet)](https://www.nuget.org/packages/AuroraScienceHub.Integrations.NoaaClient/)
[![NuGet Downloads](https://img.shields.io/nuget/dt/AuroraScienceHub.Integrations.NoaaClient?logo=nuget&label=Downloads)](https://www.nuget.org/packages/AuroraScienceHub.Integrations.NoaaClient/)
[![](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![](https://img.shields.io/badge/C%23-13.0-239120?logo=csharp)](https://learn.microsoft.com/en-us/dotnet/csharp/)
<br>
[![Build & Test](https://github.com/Aurora-Science-Hub/Integrations/actions/workflows/dotnet.yml/badge.svg)](https://github.com/Aurora-Science-Hub/Integrations/actions/workflows/dotnet.yml)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](https://opensource.org/licenses/MIT)
[![GitHub Stars](https://img.shields.io/github/stars/Aurora-Science-Hub/Integrations?style=social)](https://github.com/Aurora-Science-Hub/Integrations)

<a href="#getting-started">Getting Started</a> •
<a href="#available-packages">Available Packages</a> •
<a href="#architecture">Architecture</a> •
<a href="#development">Development</a> •
<a href="#code-style">Code Style</a> •
<a href="#testing">Testing</a> •
<a href="#license">License</a> •
<a href="#contributing">Contributing</a> •
<a href="#links">Links</a>

</div>


## Getting Started

All packages are distributed via NuGet and target **.NET 10.0** and **.NET 11.0**. Install individual packages as needed:

```bash
dotnet add package AuroraScienceHub.Integrations.NoaaClient
dotnet add package AuroraScienceHub.Integrations.DtuSpaceClient
dotnet add package AuroraScienceHub.Integrations.PcIndexOrgClient
dotnet add package AuroraScienceHub.Integrations.WdcClient
dotnet add package AuroraScienceHub.Integrations.FmiClient
```

### Quick Example

```csharp
// Register services
builder.Services.AddNoaaClients(builder.Configuration);

// Inject and use clients
public class SpaceWeatherService
{
    private readonly IRtswClient _rtswClient;

    public SpaceWeatherService(IRtswClient rtswClient)
    {
        _rtswClient = rtswClient;
    }

    public async Task<IReadOnlyList<MagnetometerRecord>> GetMagnetometerDataAsync(
        CancellationToken cancellationToken)
    {
        return await _rtswClient.GetMagnetometerDataAsync(cancellationToken);
    }
}
```

Each package provides HTTP clients for accessing external data sources with strongly-typed response models and full dependency injection support.

## Available Packages

### NOAA Space Weather Integrations

**[AuroraScienceHub.Integrations.NoaaClient](src/NoaaClient/)** - Comprehensive NOAA Space Weather data access

| Component           | Description                                                                                                                 |
|---------------------|-----------------------------------------------------------------------------------------------------------------------------|
| **RTSW Client**     | NOAA real-time solar wind feeds — 1-minute magnetometer and plasma JSON data with `active` and `source` metadata          |
| **KP-Index Client** | Geomagnetic activity indices — nowcast and forecast data (3-day and 27-day)                                                 |
| **WSA-ENLIL Client** | Solar wind forecast animation — downloads WSA-ENLIL model frames and encodes them as MP4 (H.264) via FFmpeg                          |
| **ACE Client**      | Legacy text feeds (deprecated; use RTSW instead — see [Integrations #3](https://github.com/Aurora-Science-Hub/Integrations/issues/3)) |

See [detailed documentation](src/NoaaClient/README.md) for usage examples and API reference.

### DTU Space Integrations

**[AuroraScienceHub.Integrations.DtuSpaceClient](src/DtuSpaceClient/)** - DTU Space data access

| Component           | Description                                                                                          |
|---------------------|------------------------------------------------------------------------------------------------------|
| **PC-Index Client** | Polar Cap North (PCN) index — near-real-time 1-minute quick-look CSV data (~10 minutes lag)          |

See [detailed documentation](src/DtuSpaceClient/README.md) for usage examples and API reference.

### PC Index Portal Integrations

**[AuroraScienceHub.Integrations.PcIndexOrgClient](src/PcIndexOrgClient/)** - pcindex.org data access

| Component           | Description                                                                                          |
|---------------------|------------------------------------------------------------------------------------------------------|
| **PC-Index Client** | Polar Cap South (PCS) index — near-real-time 1-minute quick-look CSV data, current day updated every minute |

See [detailed documentation](src/PcIndexOrgClient/README.md) for usage examples and API reference.

### World Data Center for Geomagnetism, Kyoto Integrations

**[AuroraScienceHub.Integrations.WdcClient](src/WdcClient/)** reads the real-time hourly Dst index in nT.
The client supports a UTC day or an inclusive range and maps missing values to `null`.
See the [package documentation](src/WdcClient/README.md) for configuration, time semantics and data usage rules.

### Finnish Meteorological Institute Integrations

**[AuroraScienceHub.Integrations.FmiClient](src/FmiClient/)** reads the FMI real-time IU and IL electrojet indices in nT.
One request returns both indices for the latest 24 hours together with UTC timestamps and magnetometer station counts.
See the [package documentation](src/FmiClient/README.md) for configuration, data semantics and usage rules.

## Architecture

This repository provides production-ready HTTP clients for external space weather data sources with the following characteristics:

- **Type-Safe Clients** - Strongly-typed HTTP clients with dependency injection support via `IHttpClientFactory`
- **Response Models** - Well-defined DTOs for all API responses with validation
- **Configuration** - Options pattern for configuring API endpoints and behavior
- **Modern .NET** - Built on .NET 10 and .NET 11 with latest C# features and performance optimizations
- **Resilience** - Built-in retry policies and error handling
- **Testability** - Designed for easy unit testing with interface-based design

### Design Principles

- **Single Responsibility** - Each client focuses on a specific data source
- **Dependency Injection** - First-class DI support for ASP.NET Core and .NET applications
- **Performance** - Optimized parsing and minimal allocations
- **Extensibility** - Easy to extend with additional data sources

## Development

### Prerequisites

- [.NET 11.0 SDK](https://dotnet.microsoft.com/download/dotnet/11.0) or later
- IDE: [Visual Studio 2025+](https://visualstudio.microsoft.com/), [Rider 2025+](https://www.jetbrains.com/rider/), or [VS Code](https://code.visualstudio.com/)
- **FFmpeg** — required for WSA-ENLIL animation encoding (see [installation instructions](#ffmpeg-installation))

### Building from Source

```bash
# Clone the repository
git clone https://github.com/Aurora-Science-Hub/Integrations.git
cd Integrations

# Restore dependencies
dotnet restore

# Build the solution
dotnet build

# Run tests
dotnet test
```

### FFmpeg Installation

The **WSA-ENLIL animation** feature requires FFmpeg to encode forecast frames into MP4 video. Install it for your platform:

**Windows:**
```powershell
winget install ffmpeg
```

**macOS:**
```bash
brew install ffmpeg
```

**Linux (Ubuntu/Debian):**
```bash
sudo apt-get install ffmpeg
```

**Linux (Fedora/RHEL):**
```bash
sudo dnf install ffmpeg-free
```

Verify the installation:
```bash
ffmpeg -version
```

## Code Style

The solution uses [EditorConfig](.editorconfig) based on [Azure SDK .NET](https://github.com/Azure/azure-sdk-for-net/blob/main/.editorconfig) to maintain consistent code style across all packages.

### Formatting Commands

```bash
# Format code before committing
dotnet format

# Verify code style compliance
dotnet format --verify-no-changes
```

### Code Quality Standards

- Nullable reference types enabled
- Warnings treated as errors
- Latest C# language version
- Code style enforcement in build
- Embedded debug symbols in packages

## Testing

Unit tests are located in the `tests/UnitTests/` directory.

### Test Framework

- **xUnit** - Test execution framework
- **Moq** - Mocking library for unit tests
- **Embedded Resources** - Test data stored as embedded resources for reproducibility

### Running Tests

```bash
# Run all tests
dotnet test

# Run tests in watch mode
dotnet watch test --project tests/UnitTests/UnitTests.csproj
```

### Test Coverage

The project maintains comprehensive test coverage for all data parsers and client implementations, ensuring data integrity and API reliability.

## License

This project is licensed under the MIT License. See [LICENSE](LICENSE) file for details.

## Contributing

We welcome contributions! When contributing to this repository:

1. Follow the established code style (enforced by EditorConfig)
2. Run `dotnet format` before committing
3. Ensure all tests pass with `dotnet test`
4. Update relevant README files for your changes
5. Keep packages focused and loosely coupled
6. Add unit tests for new features

### Reporting Issues

Please report bugs and feature requests on the [GitHub Issues](https://github.com/Aurora-Science-Hub/Integrations/issues) page.

## Links

- **NuGet Package**: [AuroraScienceHub.Integrations.NoaaClient](https://www.nuget.org/packages/AuroraScienceHub.Integrations.NoaaClient/)
- **Source Code**: [GitHub Repository](https://github.com/Aurora-Science-Hub/Integrations)
- **Issue Tracker**: [GitHub Issues](https://github.com/Aurora-Science-Hub/Integrations/issues)
- **Changelog**: [CHANGELOG.md](CHANGELOG.md)
- **Release Notes**: [RELEASE_NOTES.md](docs/ReleaseNotes_Integrations_v1.md)

## Acknowledgments

This project integrates data from the **NOAA Space Weather Prediction Center**. We thank NOAA and NASA for providing free and open access to space weather data.
