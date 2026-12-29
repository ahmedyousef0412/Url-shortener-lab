FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

COPY src/UrlShortener.Api/UrlShortener.Api.csproj src/UrlShortener.Api/

RUN dotnet restore src/UrlShortener.Api/UrlShortener.Api.csproj

COPY src/ src/

RUN dotnet publish src/UrlShortener.Api/UrlShortener.Api.csproj -c Release -o /app --no-restore

#

FROM mcr.microsoft.com/dotnet/aspnet:10.0

WORKDIR /app

COPY --from=build /app .

USER $APP_UID

EXPOSE 8080

ENTRYPOINT ["dotnet", "UrlShortener.Api.dll"]
