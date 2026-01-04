# =========================
# Stage 1 - Build
# =========================
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY . .
RUN dotnet publish -c Release -o /app/publish

# =========================
# Stage 2 - Runtime
# =========================
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish .

# Porta gRPC
EXPOSE 5242

# Força HTTP/2
ENV ASPNETCORE_URLS=http://0.0.0.0:5242
ENV ASPNETCORE_ENVIRONMENT=Production

ENTRYPOINT ["dotnet", "GrpcOrderServer.dll"]