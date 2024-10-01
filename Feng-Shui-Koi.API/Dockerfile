FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080 8081

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ENV BUILD_CONFIGURATION=Release

WORKDIR /src
COPY ["Feng-Shui-Koi.API/Feng-Shui-Koi.API.csproj", "Feng-Shui-Koi.API/"]
COPY ["Feng-Shui-Koi.Repository/Feng-Shui-Koi.Repository.csproj", "Feng-Shui-Koi.Repository/"]
COPY ["Feng-Shui-Koi.Domain/Feng-Shui-Koi.Domain.csproj", "Feng-Shui-Koi.Domain/"]
RUN dotnet restore "./Feng-Shui-Koi.API/Feng-Shui-Koi.API.csproj"
COPY . .
WORKDIR "/src/Feng-Shui-Koi.API"
RUN dotnet build "./Feng-Shui-Koi.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
RUN dotnet publish "./Feng-Shui-Koi.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

ENV ASPNETCORE_ENVIRONMENT=Production
ENV ASPNETCORE_URLS="http://*:8080;http://*:8081"


ENTRYPOINT ["dotnet", "Feng-Shui-Koi.API.dll"]
