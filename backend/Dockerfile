# ASP.NET Core API image (used by Render and any Docker host).
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY Vintage.sln ./
COPY src/Vintage.Domain/Vintage.Domain.csproj src/Vintage.Domain/
COPY src/Vintage.Application/Vintage.Application.csproj src/Vintage.Application/
COPY src/Vintage.Infrastructure/Vintage.Infrastructure.csproj src/Vintage.Infrastructure/
COPY src/Vintage.Api/Vintage.Api.csproj src/Vintage.Api/
RUN dotnet restore src/Vintage.Api/Vintage.Api.csproj
COPY src/ src/
RUN dotnet publish src/Vintage.Api/Vintage.Api.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
# The app runs as a non-root user; give it a writable uploads folder.
RUN mkdir -p /app/wwwroot/uploads && chown -R $APP_UID /app/wwwroot
ENV ASPNETCORE_HTTP_PORTS=10000 \
    ASPNETCORE_ENVIRONMENT=Production
EXPOSE 10000
USER $APP_UID
ENTRYPOINT ["dotnet", "Vintage.Api.dll"]
