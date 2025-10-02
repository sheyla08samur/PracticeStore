FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["ActividadEnClase.Api/ActividadEnClase.Api.csproj", "ActividadEnClase.Api/"]
COPY ["ActividadEnClase.Application/ActividadEnClase.Application.csproj", "ActividadEnClase.Application/"]
COPY ["ActividadEnClase.Domain/ActividadEnClase.Domain.csproj", "ActividadEnClase.Domain/"]
COPY ["ActividadEnClase.Infrastructure/ActividadEnClase.Infrastructure.csproj", "ActividadEnClase.Infrastructure/"]
RUN dotnet restore "./ActividadEnClase.Api/ActividadEnClase.Api.csproj"
COPY . .
WORKDIR "/src/ActividadEnClase.Api"
RUN dotnet build "./ActividadEnClase.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./ActividadEnClase.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ActividadEnClase.Api.dll"]
