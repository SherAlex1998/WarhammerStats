FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /source
COPY Directory.Build.props .
COPY src/WarhammerStats.TelegramBot src/WarhammerStats.TelegramBot
COPY src/WarhammerStats.Bot src/WarhammerStats.Bot
RUN dotnet publish src/WarhammerStats.Bot -c Release -o /app

FROM mcr.microsoft.com/dotnet/runtime:10.0
WORKDIR /app
COPY --from=build /app .
USER $APP_UID
ENTRYPOINT ["dotnet", "WarhammerStats.Bot.dll"]
