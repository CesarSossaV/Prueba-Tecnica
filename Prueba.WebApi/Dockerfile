# Etapa 1: Build
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copiar archivos de proyecto
COPY ["Prueba.WebApi/Prueba.WebApi.csproj", "Prueba.WebApi/"]
COPY ["Prueba.Aplication/Prueba.Aplication.csproj", "Prueba.Aplication/"]
COPY ["Prueba.Data/Prueba.Data.csproj", "Prueba.Data/"]
COPY ["Prueba.domain/Prueba.Domain.csproj", "Prueba.domain/"]

# Restaurar dependencias
RUN dotnet restore "Prueba.WebApi/Prueba.WebApi.csproj"

# Copiar todo el código fuente
COPY . .

# Compilar el proyecto
WORKDIR "/src/Prueba.WebApi"
RUN dotnet build "Prueba.WebApi.csproj" -c Release -o /app/build

# Etapa 2: Publish
FROM build AS publish
RUN dotnet publish "Prueba.WebApi.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Etapa 3: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Prueba.WebApi.dll"]