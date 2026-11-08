
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["EuFuiEncontrado.Mvc.csproj", "./"]
RUN dotnet restore "EuFuiEncontrado.Mvc.csproj"

COPY . .
RUN dotnet publish "EuFuiEncontrado.Mvc.csproj" \
    -c Release \
    -o /app/publish \
    /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_ENVIRONMENT=Production

CMD ["sh", "-c", "printf '%s' \"$GOOGLE_CREDENTIALS_BASE64\" | base64 -d > /tmp/google-credentials.json && export GOOGLE_APPLICATION_CREDENTIALS=/tmp/google-credentials.json && exec dotnet EuFuiEncontrado.Mvc.dll --urls http://0.0.0.0:${PORT:-8080}"]