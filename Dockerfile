# Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build-env

WORKDIR /app

COPY . .

RUN dotnet publish ./EuFuiEncontrado.Mvc/EuFuiEncontrado.Mvc.csproj -c Release -o output

# Runtime
FROM mcr.microsoft.com/playwright/dotnet:v1.62.0-noble

WORKDIR /app

# Instala o ASP.NET Core Runtime 8
RUN apt-get update \
    && apt-get install -y aspnetcore-runtime-8.0 \
    && rm -rf /var/lib/apt/lists/*

COPY --from=build-env /app/output .

ENTRYPOINT ["dotnet", "EuFuiEncontrado.Mvc.dll"]