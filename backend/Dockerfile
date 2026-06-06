# Build stage: restore and publish the API and its project references.
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy project files first to maximise layer caching on restore.
COPY Epoch.Core/Epoch.Core.csproj Epoch.Core/
COPY Epoch.Infrastructure/Epoch.Infrastructure.csproj Epoch.Infrastructure/
COPY Epoch.Api/Epoch.Api.csproj Epoch.Api/
RUN dotnet restore Epoch.Api/Epoch.Api.csproj

COPY . .
RUN dotnet publish Epoch.Api/Epoch.Api.csproj -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage: only the published output on the smaller ASP.NET image.
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

# curl is used by the container healthcheck; the base image does not ship it.
RUN apt-get update \
    && apt-get install -y --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/*

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:5000
EXPOSE 5000

HEALTHCHECK --interval=10s --timeout=5s --start-period=30s --retries=5 \
    CMD curl -fsS http://localhost:5000/health || exit 1

ENTRYPOINT ["dotnet", "Epoch.Api.dll"]
