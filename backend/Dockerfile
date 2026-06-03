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
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:5000
EXPOSE 5000

ENTRYPOINT ["dotnet", "Epoch.Api.dll"]
