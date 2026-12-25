# Build from the repository root: docker build -f src/RiversideGym.Web/Dockerfile .
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /repo

# Restore first so the package layer is cached between code changes.
COPY global.json Directory.Build.props Directory.Packages.props .editorconfig ./
COPY src/RiversideGym.Core/RiversideGym.Core.csproj src/RiversideGym.Core/
COPY src/RiversideGym.Infrastructure/RiversideGym.Infrastructure.csproj src/RiversideGym.Infrastructure/
COPY src/RiversideGym.Web/RiversideGym.Web.csproj src/RiversideGym.Web/
RUN dotnet restore src/RiversideGym.Web/RiversideGym.Web.csproj

COPY src/ src/
RUN dotnet publish src/RiversideGym.Web/RiversideGym.Web.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "RiversideGym.Web.dll"]
