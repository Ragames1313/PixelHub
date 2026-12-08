# Etapa 1: restaurar, compilar y publicar la aplicación
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["PixelHub/PixelHub.csproj", "PixelHub/"]
RUN dotnet restore "PixelHub/PixelHub.csproj"

COPY . .
WORKDIR /src/PixelHub
RUN dotnet publish "PixelHub.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Etapa 2: ejecutar solo los archivos publicados
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "PixelHub.dll"]