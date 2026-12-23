
# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

# Copy complete solution
COPY . .

# Restore API and referenced projects
RUN dotnet restore Healthcare.API/Healthcare.API.csproj

# Publish API
WORKDIR /src/Healthcare.API

RUN dotnet publish Healthcare.API.csproj \
    -c Release \
    -o /app/publish \
    --no-restore \
    /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

WORKDIR /app

COPY --from=build /app/publish .

EXPOSE 10000

# Start API on Render's assigned port
CMD ["sh", "-c", "dotnet Healthcare.API.dll --urls http://0.0.0.0:${PORT:-10000}"]
