# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0-preview AS build
WORKDIR /src

# Copy central package management files from api (shared)
COPY ["api/Directory.Build.props", "api/"]
COPY ["api/Directory.Packages.props", "api/"]

# Copy project files
COPY ["worker/FlashX.Worker/FlashX.Worker.csproj", "worker/FlashX.Worker/"]
COPY ["api/src/FlashX.Core/FlashX.Core.csproj", "api/src/FlashX.Core/"]
COPY ["api/src/FlashX.Infrastructure/FlashX.Infrastructure.csproj", "api/src/FlashX.Infrastructure/"]

# Restore dependencies
RUN dotnet restore "worker/FlashX.Worker/FlashX.Worker.csproj"

# Copy all source files
COPY ["worker/", "worker/"]
COPY ["api/src/", "api/src/"]

# Build the application
WORKDIR "/src/worker/FlashX.Worker"
RUN dotnet build "FlashX.Worker.csproj" -c Release -o /app/build

# Publish stage
FROM build AS publish
RUN dotnet publish "FlashX.Worker.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage - use aspnet base for EF Core compatibility
FROM mcr.microsoft.com/dotnet/aspnet:10.0-preview AS final
WORKDIR /app

# Copy published files
COPY --from=publish /app/publish .

# Health check for Kubernetes
HEALTHCHECK --interval=30s --timeout=3s --start-period=5s --retries=3 \
    CMD pgrep -x dotnet || exit 1

ENTRYPOINT ["dotnet", "FlashX.Worker.dll"]

