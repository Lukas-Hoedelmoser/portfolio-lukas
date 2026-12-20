# Build-Stage
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src

COPY ["Portfolio.Lukas.Web/Portfolio.Lukas.Web.csproj", "Portfolio.Lukas.Web/"]
RUN dotnet restore "Portfolio.Lukas.Web/Portfolio.Lukas.Web.csproj"

COPY Portfolio.Lukas.Web/ Portfolio.Lukas.Web/
WORKDIR /src/Portfolio.Lukas.Web
RUN dotnet publish "Portfolio.Lukas.Web.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime-Stage
FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS final
WORKDIR /app
EXPOSE 8080

COPY --from=build /app/publish .
USER $APP_UID
ENTRYPOINT ["dotnet", "Portfolio.Lukas.Web.dll"]

