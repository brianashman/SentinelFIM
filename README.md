![Build](https://github.com/brianashman/SentinelFIM/actions/workflows/dotnet.yml/badge.svg)
![License](https://img.shields.io/github/license/brianashman/SentinelFIM)
![.NET](https://img.shields.io/badge/.NET-11-blue)
# SentinelFIM

SentinelFIM is a cross-platform File Integrity Monitoring (FIM) platform built with C# and .NET that detects unauthorized file changes through cryptographic integrity verification, baseline analysis, and continuous monitoring.

By establishing a trusted baseline with optional cloud-based persistence, and validating filesystem state against that baseline, SentinelFIM can identify unexpected modifications, file deletions, and integrity violations that may indicate tampering, malware activity, configuration drift, or unauthorized system changes.

Rather than being designed as a single-purpose utility, SentinelFIM is built as an extensible monitoring platform. Monitoring, hashing, persistence, reporting, and presentation concerns are separated into independent components, allowing new capabilities to be introduced without modifying existing business logic.

---

## Quick Start

Preview baseline creation file search:
```bash
sentinelfim baseline create <your-target-directory> --preview
```

Create a baseline (Format defaults to JSON):

```bash
sentinelfim baseline create <your-target-directory> \
	--format json \
	--output baseline \
```

Choose your preferred storage provider for baseline persistence (Local file system & azure blob storage currently supported). Configure the appropriate options:
```bash
Azure Blob Storage:
sentinelfim baseline create <your-target-directory> \
	--format <format> \
	--output <baseline-file> \
	--storage azure \
	--storage-account <your-azure-storage-account> \
	--storage-container <your-azure-storage-container> \
```
Monitor the baseline for changes:
```bash
sentinelfim baseline monitor <baseline-file> 
```

Command-line options and usage information can be found in the CLI help and info:
```bash
sentinelfim info
sentinelfim --help
```

Formats
- JSON (default)
- XML

Hash Algorithms
- SHA-256 (default)
- SHA-384
- SHA-512
- SHA-1
- MD5

Storage Providers
- Local File System (Default)
- Azure Blob Storage

Monitoring Engines
- Event (default)
- Polling

---

## Installation

### Option 1: Download Release (Recommended)

Download the latest release from the GitHub Releases page.

Optionally use provided installation scripts to install SentinelFIM globally on your system.

---

### Option 2: Build From Source

Note: Building from source requires .NET 11 SDK or later.

Clone the repository:

```bash
git clone https://github.com/brianashman/SentinelFIM
cd SentinelFIM
```

Publish the project using your preferred method:

```bash

SingleFile, self-contained executable:
dotnet publish -c Release -r <runtime-id> --self-contained false -p:PublishSingleFile=true -o <your-output-directory>

SingleFile, self-contained executable (Windows x64):
dotnet publish -c Release -r <runtime-id> --self-contained true -p:PublishSingleFile=true -o <your-output-directory>
```
Run the published executable from your output directory:
```bash
cd <your-output-directory>
./sentinelfim.exe
```

---

## Features

### Integrity Monitoring

- Cryptographic file integrity verification
- Baseline generation and persistence
- Baseline comparison and validation
- File modification detection
- File deletion detection
- Event-driven monitoring
- Polling-based monitoring
- Directory deletion detection
- Storage-provider independent monitoring
- Multiple monitoring engine support
- Recursive directory monitoring
- Monitoring status events and lifecycle notifications
- Cancellation-aware long-running monitoring operations

### Persistence

- Local file-system baseline persistence
- Azure Blob Storage baseline persistence
- Storage-provider abstraction

### Baseline Management

- JSON baseline persistence
- XML baseline persistence
- Baseline document metadata support
- Recursive and non-recursive baseline generation
- Absolute path normalization
- Baseline loading and validation

### Architecture & Extensibility

- Layered architecture
- Dependency injection throughout the application
- Provider-based hashing architecture
- Factory-based provider selection
- Swappable monitoring implementations
- Implementation-independent monitoring abstractions
- Separation of presentation, application, domain, and infrastructure concerns
- Cross-platform .NET architecture
- Pluggable monitoring engines

### Platform Support

- Command-Line Interface (CLI)
- Cross-platform architecture
- Planned desktop GUI support

---

## Architecture

<img src="docs/Excalidraw/SentinelFIM_1.0.0_excalidraw.png" width="500">


The editable source for the Excalidraw diagram can be found in:

```text
docs/Excalidraw/SentinelFIM.excalidraw
```


SentinelFIM follows a layered architecture that separates monitoring, hashing, persistence, reporting, and presentation concerns into independent components.

The core application logic remains implementation-agnostic while infrastructure components provide monitoring, hashing, storage, and future reporting capabilities through interchangeable implementations.

This architecture enables long-term growth while maintaining clear separation of concerns and supporting future monitoring technologies, hashing algorithms, export formats, storage providers, and user interfaces.

Additional architectural information can be found in:

```text
docs/architecture-overview.md
```

---

## Planned Enhancements

### Cloud & Storage
- Additional baseline formats
- Additional hash algorithms
- Additional persistence providers
- Encrypted baseline storage

### Monitoring

- In-memory monitoring mode
- Additional monitoring providers
- Headless daemon/service execution

### Reporting

- Extensible export provider model

### User Experience

- Desktop GUI
- Enhanced monitoring views
- Alert management improvements
- Improved configuration management

### Quality & Testing

- CI/CD pipeline
- Automated build validation
- Expanded integration test coverage
- Functional testing suite
- Native AOT evaluation

---

## Status

**Version:** 1.0.0

SentinelFIM is an actively developed security and systems engineering project focused on file integrity monitoring, tamper detection, and extensible monitoring architectures.

Current Release Highlights

• Event-driven file integrity monitoring
• Polling-based monitoring
• JSON and XML baseline formats
• Azure Blob Storage integration
• Multiple cryptographic hash algorithms
• Extensible provider-based architecture


---

## Development Notes

The architecture, application logic, and first-party source code for this project were designed and implemented manually.

AI was used as a learning resource for conceptual explanations, architecture discussions, debugging assistance, documentation support, and technical research.

GitHub Copilot autocomplete was occasionally used to generate repetitive code patterns, boilerplate code, and small implementation snippets based on existing project code. AI was not used to generate complete application features, architectural designs, or significant portions of project logic.

All architectural decisions, implementations, testing strategies, and final code remain developer-directed and manually reviewed before inclusion in the project.

---

## Design Decisions

Detailed architectural decisions can be found in:

```text
docs/design-decisions.md
```

---

## License

MIT License
