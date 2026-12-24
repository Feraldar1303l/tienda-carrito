FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /repo

COPY global.json Directory.Build.props ./
COPY src/Backend/Entities/*.csproj src/Backend/Entities/
COPY src/Backend/Business/*.csproj src/Backend/Business/
COPY src/Backend/Data/*.csproj src/Backend/Data/
COPY src/Backend/Front/*.csproj src/Backend/Front/
RUN dotnet restore src/Backend/Front/GestionTiendas.Front.csproj

COPY src/Backend/ src/Backend/
COPY database/sql-server/04_SeedData.sql database/sql-server/
RUN dotnet publish src/Backend/Front/GestionTiendas.Front.csproj -c Release --no-restore -o /app

FROM mcr.microsoft.com/dotnet/aspnet:8.0-alpine
RUN apk add --no-cache icu-libs
ENV DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=false
WORKDIR /app
COPY --from=build /app .
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "GestionTiendas.Front.dll"]
