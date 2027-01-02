FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /source
COPY Directory.Build.props .
COPY src/WarhammerStats.Database src/WarhammerStats.Database
COPY src/WarhammerStats.TelegramBot src/WarhammerStats.TelegramBot
COPY src/WarhammerStats.Api src/WarhammerStats.Api
RUN dotnet publish src/WarhammerStats.Api -c Release -r linux-x64 --no-self-contained -o /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
RUN mkdir -p /home/app/.aspnet/DataProtection-Keys && chown -R $APP_UID Images /home/app/.aspnet
USER $APP_UID
ENTRYPOINT ["dotnet", "WarhammerStats.Api.dll"]
