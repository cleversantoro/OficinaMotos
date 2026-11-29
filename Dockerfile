# Stage 1: Build & Publish
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY src/OficinaMotos.Domain/OficinaMotos.Domain.csproj src/OficinaMotos.Domain/
COPY src/OficinaMotos.Application/OficinaMotos.Application.csproj src/OficinaMotos.Application/
COPY src/OficinaMotos.Infrastructure/OficinaMotos.Infrastructure.csproj src/OficinaMotos.Infrastructure/
COPY src/OficinaMotos.API/OficinaMotos.API.csproj src/OficinaMotos.API/

RUN dotnet restore src/OficinaMotos.API/OficinaMotos.API.csproj

COPY src/ src/
RUN dotnet publish src/OficinaMotos.API/OficinaMotos.API.csproj \
    -c Release \
    -o /app/publish \
    --no-restore

# Stage 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

COPY --from=build /app/publish .

USER app
EXPOSE 8080

HEALTHCHECK --interval=30s --timeout=5s --start-period=15s --retries=3 \
    CMD bash -c 'exec 3<>/dev/tcp/127.0.0.1/8080 && printf "GET /health/live HTTP/1.1\r\nHost: localhost\r\nConnection: close\r\n\r\n" >&3 && grep -q "200 OK" <&3' || exit 1

ENTRYPOINT ["dotnet", "OficinaMotos.API.dll"]
