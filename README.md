# Grammarly MCP Server

A lightweight Model Context Protocol (MCP) server that provides Grammarly's grammar checking capabilities through a standardized protocol interface.

## 🏗️ Architecture

Built with .NET 9 and Aspire for cloud-native deployment to Azure. Uses Microsoft's official MCP SDK for protocol compliance.

```
┌─────────────────┐    ┌──────────────────┐    ┌─────────────────┐
│   MCP Client    │───▶│  Grammarly MCP   │───▶│  Grammarly API  │
│ (Claude, etc.)  │    │     Server       │    │    Service      │
└─────────────────┘    └──────────────────┘    └─────────────────┘
```

## 🚀 Quick Start

### Prerequisites
- .NET 9 SDK
- Visual Studio 2024 or VS Code with C# extensions
- Azure CLI (for deployment)
- Docker (for local development)

### Local Development
```bash
# Clone the repository
git clone https://github.com/MichaelShmalkoProCoder/grammarly-mcp.git
cd grammarly-mcp

# Run with Aspire
dotnet run --project src/GrammarlyMCP.AppHost
```

### Using the MCP Server
The server exposes several tools through the MCP protocol:

- **Grammar Check**: Analyzes text for grammar errors and provides corrections
- **Writing Enhancement**: Suggests style improvements and clarity enhancements  
- **Text Analysis**: Provides detailed writing statistics and insights

## 📁 Project Structure

```
grammarly-mcp/
├── src/
│   ├── GrammarlyMCP.AppHost/          # Aspire orchestration host
│   ├── GrammarlyMCP.Server/           # MCP server implementation  
│   └── GrammarlyMCP.Core/             # Shared business logic & models
├── tests/                             # Unit and integration tests
├── infra/                             # Azure Bicep templates
├── .github/workflows/                 # CI/CD pipelines
├── docs/                             # Documentation
└── README.md
```

## 🔧 Configuration

The server uses Azure Key Vault for secret management in production. For local development, use `appsettings.Development.json`:

```json
{
  "Grammarly": {
    "ApiKey": "your-grammarly-api-key",
    "BaseUrl": "https://api.grammarly.com"
  }
}
```

## 🚢 Deployment

Deploy to Azure using the provided Bicep templates:

```bash
# Deploy infrastructure
az deployment group create \
  --resource-group rg-grammarly-mcp \
  --template-file infra/main.bicep \
  --parameters @infra/parameters/prod.json

# Deploy application (automated via GitHub Actions)
```

## 📖 Documentation

- [Implementation Plan](docs/implementation-plan.md) - Detailed development roadmap
- [API Reference](docs/api-reference.md) - MCP tools and schemas
- [Deployment Guide](docs/deployment.md) - Azure deployment instructions
- [Contributing](docs/contributing.md) - Development guidelines

## 🧪 Testing

```bash
# Run unit tests
dotnet test tests/GrammarlyMCP.Server.Tests/

# Run integration tests
dotnet test tests/GrammarlyMCP.Integration.Tests/

# Run all tests with coverage
dotnet test --collect:"XPlat Code Coverage"
```

## 🏷️ License

MIT License - see [LICENSE](LICENSE) file for details.

## 🤝 Contributing

We welcome contributions! Please see our [Contributing Guide](docs/contributing.md) for details.

---

**Built with ❤️ using .NET 9 and Aspire**
