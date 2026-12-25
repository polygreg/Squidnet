# Snags

Problems that agents had with the build or the environment, and how to bypass them.

- **Claude (cloud container)**: The .NET 11 SDK is not installed. Download `https://dot.net/v1/dotnet-install.sh`, run it with `--version 11.0.101 --install-dir /root/.dotnet`, then add `/root/.dotnet` to `PATH`.
- **Claude (cloud container)**: LocalDB is not available on Linux and the Docker daemon does not start automatically. Start `dockerd` in the background, run `mcr.microsoft.com/mssql/server:2025-latest`, then set the environment variable `ConnectionStrings__DefaultConnection`.
- **Claude (cloud container)**: The Roslynk MCP was not available. Use the `dotnet` CLI.
