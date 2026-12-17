# syntax=docker/dockerfile:1

FROM node:24-bookworm-slim AS styles
WORKDIR /src/src/LRentACar.Web
COPY src/LRentACar.Web/package*.json ./
RUN npm ci
COPY src/ /src/src/
RUN npm run build:css

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS publish
WORKDIR /src
COPY global.json LRentACar.slnx ./
COPY src/LRentACar.Core/*.csproj src/LRentACar.Core/
COPY src/LRentACar.Infrastructure/*.csproj src/LRentACar.Infrastructure/
COPY src/LRentACar.Web/*.csproj src/LRentACar.Web/
RUN dotnet restore src/LRentACar.Web/LRentACar.Web.csproj
COPY src/ ./src/
COPY --from=styles /src/src/LRentACar.Web/wwwroot/css/ ./src/LRentACar.Web/wwwroot/css/
RUN dotnet publish src/LRentACar.Web/LRentACar.Web.csproj --configuration Release --no-restore --output /app/publish -p:SkipTailwindBuild=true
RUN test -s /app/publish/wwwroot/_framework/blazor.web.js

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
ENV ASPNETCORE_ENVIRONMENT=Production \
    ASPNETCORE_HTTP_PORTS=8080 \
    Data__Directory=/app/data
RUN mkdir -p /app/data && chown 1654:1654 /app/data
COPY --from=publish --chown=1654:1654 /app/publish/ ./
USER 1654:1654
EXPOSE 8080
ENTRYPOINT ["dotnet", "LRentACar.Web.dll"]
