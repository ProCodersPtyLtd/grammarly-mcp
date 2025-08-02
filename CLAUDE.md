# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Build and Development Commands

### Building the Application
```bash
# Build the entire solution
dotnet build

# Build a specific project
dotnet build src/GrammarlyMCP.Server/GrammarlyMCP.Server.csproj

# Run the Aspire AppHost (orchestrates all services)
dotnet run --project src/GrammarlyMCP.AppHost
```

### Running Tests
```bash
# Run all tests in the solution
dotnet test

# Run unit tests only
dotnet test tests/GrammarlyMCP.Server.Tests/

# Run integration tests only
dotnet test tests/GrammarlyMCP.Integration.Tests/

# Run tests with coverage
dotnet test --collect:"XPlat Code Coverage"

# Run a single test
dotnet test --filter "FullyQualifiedName~TestClassName.TestMethodName"
```

### Code Quality
```bash
# Format code (requires dotnet format tool)
dotnet format

# Analyze code with built-in analyzers
dotnet build /p:TreatWarningsAsErrors=true
```

## High-Level Architecture

This is a .NET 8 Aspire application implementing a Model Context Protocol (MCP) server for Grammarly integration. The architecture follows cloud-native patterns with Azure deployment in mind.

### Key Components

1. **GrammarlyMCP.AppHost** - Aspire orchestration host that manages service discovery and local development experience. Currently references non-existent projects (ApiService, Web) that need to be updated to point to the actual MCP server.

2. **GrammarlyMCP.Server** - The main MCP server implementation. Currently contains placeholder weather forecast code that needs to be replaced with MCP protocol handling and Grammarly integration.

3. **GrammarlyMCP.Core** - Shared business logic and models. Will contain Grammarly API client, domain models, and core MCP tool implementations.

4. **GrammarlyMCP.ServiceDefaults** - Common Aspire service configurations including OpenTelemetry, health checks, service discovery, and resilience patterns.

### Aspire Integration

The application uses .NET Aspire for:
- Service orchestration and discovery
- Built-in observability (OpenTelemetry metrics, traces, logs)
- Health checks at `/health` and `/alive` endpoints (development only)
- Resilience patterns (retry, circuit breaker) via standard handlers
- Local development dashboard for monitoring services

### MCP Implementation Plan

According to the implementation plan, the server will expose three main MCP tools:
1. Grammar Check - Analyzes text for errors and provides corrections
2. Writing Enhancement - Suggests style improvements based on writing goals
3. Text Analysis - Provides detailed writing statistics

The MCP server will use stdio transport for communication and integrate with Microsoft's official MCP SDK (ModelContextProtocol package - not yet installed).

### Deployment Target

The application is designed for Azure deployment using:
- Azure Container Apps for serverless container hosting
- Azure Key Vault for secrets management (Grammarly API keys)
- Application Insights for monitoring
- Bicep templates for infrastructure as code (in `/infra` directory)

### Current State

The project is in early setup phase. The AppHost references projects that don't exist yet (ApiService, Web), and the Server project contains template code. Next steps involve:
1. Installing the Microsoft MCP SDK
2. Implementing MCP protocol handling
3. Creating Grammarly API client integration
4. Fixing project references in AppHost