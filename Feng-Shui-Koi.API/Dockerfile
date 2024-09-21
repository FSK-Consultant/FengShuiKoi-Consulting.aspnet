#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

#Depending on the operating system of the host machines(s) that will build or run the containers, the image specified in the FROM statement may need to be changed.
#For more information, please see https://aka.ms/containercompat

FROM mcr.microsoft.com/dotnet/aspnet:8.0-nanoserver-1809 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:8.0-nanoserver-1809 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Feng-Shui-Koi.API/Feng-Shui-Koi.API.csproj", "Feng-Shui-Koi.API/"]
COPY ["Feng-Shui-Koi.Repository/Feng-Shui-Koi.Repository.csproj", "Feng-Shui-Koi.Repository/"]
COPY ["Feng-Shui-Koi.Domain/Feng-Shui-Koi.Domain.csproj", "Feng-Shui-Koi.Domain/"]
RUN dotnet restore "./Feng-Shui-Koi.API/Feng-Shui-Koi.API.csproj"
COPY . .
WORKDIR "/src/Feng-Shui-Koi.API"
RUN dotnet build "./Feng-Shui-Koi.API.csproj" -c %BUILD_CONFIGURATION% -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Feng-Shui-Koi.API.csproj" -c %BUILD_CONFIGURATION% -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Feng-Shui-Koi.API.dll"]