# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0-preview AS build
WORKDIR /src

# Copy central package management files
COPY ["Directory.Build.props", "./"]
COPY ["Directory.Packages.props", "./"]

# Copy project files
COPY ["src/FlashX.Api/FlashX.Api.csproj", "src/FlashX.Api/"]
COPY ["src/FlashX.Core/FlashX.Core.csproj", "src/FlashX.Core/"]
COPY ["src/FlashX.Infrastructure/FlashX.Infrastructure.csproj", "src/FlashX.Infrastructure/"]

# Restore dependencies
RUN dotnet restore "src/FlashX.Api/FlashX.Api.csproj"

# Copy all source files
COPY ["src/", "src/"]

# Build the application
WORKDIR "/src/src/FlashX.Api"
RUN dotnet build "FlashX.Api.csproj" -c Release -o /app/build

# Publish stage
FROM build AS publish
RUN dotnet publish "FlashX.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0-preview AS final
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

# Copy published files
COPY --from=publish /app/publish .

# Set environment variables
ENV ASPNETCORE_URLS=http://+:8080

ENTRYPOINT ["dotnet", "FlashX.Api.dll"]

