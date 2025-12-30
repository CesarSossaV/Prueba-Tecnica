# Proyecto Prueba

## ?? Descripción

Este es un proyecto de API REST desarrollado con .NET 9 siguiendo una arquitectura en capas (Clean Architecture). El proyecto está diseñado para gestionar un sistema de inventario utilizando Entity Framework Core y SQL Server.

## ??? Arquitectura del Proyecto

El proyecto está estructurado en las siguientes capas:

```
Prueba/
??? Prueba.WebApi/          # Capa de presentación (API REST)
??? Prueba.Aplication/      # Capa de aplicación (Lógica de negocio)
??? Prueba.Data/            # Capa de acceso a datos (EF Core, Repositorios)
??? Prueba.Domain/          # Capa de dominio (Entidades, Interfaces)
??? docker-compose.yml      # Configuración de Docker para SQL Server
```

### Responsabilidades por Capa

- **Prueba.WebApi**: Controladores, endpoints, configuración de Swagger/OpenAPI
- **Prueba.Aplication**: Servicios de aplicación, DTOs, lógica de negocio
- **Prueba.Data**: DbContext, Repositorios, Configuraciones de EF Core
- **Prueba.Domain**: Entidades del dominio, interfaces, modelos de negocio

## ?? Requisitos Previos

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop) (para SQL Server)
- Visual Studio 2022 (v17.8 o superior) o Visual Studio Code
- SQL Server Management Studio (opcional, para administrar la base de datos)

## ?? Configuración e Instalación

### 1. Clonar el Repositorio

```bash
git clone <url-del-repositorio>
cd Prueba
```

### 2. Iniciar SQL Server con Docker

El proyecto incluye un archivo `docker-compose.yml` configurado con SQL Server 2022.

```bash
docker-compose up -d
```

**Credenciales de SQL Server:**
- **Servidor**: `localhost,1433`
- **Usuario**: `sa`
- **Contraseña**: `Password123!`
- **Nombre del contenedor**: `sqlserver_inventario`

### 3. Restaurar Dependencias

```bash
dotnet restore
```

### 4. Configurar la Cadena de Conexión

Edite el archivo `Prueba.WebApi/appsettings.json` y agregue la cadena de conexión:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost,1433;Database=InventarioDB;User Id=sa;Password=Password123!;TrustServerCertificate=True;"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

### 5. Aplicar Migraciones de Entity Framework

```bash
# Instalar EF Core Tools (si no está instalado)
dotnet tool install --global dotnet-ef

# Crear la migración inicial
dotnet ef migrations add InitialCreate --project Prueba.Data --startup-project Prueba.WebApi

# Actualizar la base de datos
dotnet ef database update --project Prueba.Data --startup-project Prueba.WebApi
```

### 6. Ejecutar el Proyecto

```bash
# Desde la raíz del proyecto
dotnet run --project Prueba.WebApi

# O desde Visual Studio: Presionar F5 o Ctrl+F5
```

## ?? Uso de la API

### Swagger UI

Una vez que el proyecto esté en ejecución, acceda a la documentación interactiva de la API:

```
https://localhost:<puerto>/swagger
```

### Endpoints Disponibles

La API incluye los siguientes endpoints (dependerá de los controladores implementados):

```
GET    /api/[controller]          - Obtener todos los registros
GET    /api/[controller]/{id}     - Obtener un registro por ID
POST   /api/[controller]          - Crear un nuevo registro
PUT    /api/[controller]/{id}     - Actualizar un registro existente
DELETE /api/[controller]/{id}     - Eliminar un registro
```

## ?? Pruebas

### Ejecutar todas las pruebas

```bash
dotnet test
```

### Ejecutar pruebas de un proyecto específico

```bash
dotnet test Prueba.Tests
```

## ?? Paquetes NuGet Utilizados

### Prueba.WebApi
- `Microsoft.AspNetCore.OpenApi` (9.0.11)
- `Swashbuckle.AspNetCore` (9.0.6)

### Prueba.Data
- `Microsoft.EntityFrameworkCore` (9.0.11)
- `Microsoft.EntityFrameworkCore.SqlServer` (9.0.11)

## ??? Comandos Útiles

### Docker

```bash
# Ver los contenedores en ejecución
docker ps

# Detener el contenedor de SQL Server
docker-compose down

# Ver logs del contenedor
docker logs sqlserver_inventario

# Reiniciar el contenedor
docker-compose restart
```

### Entity Framework

```bash
# Crear una nueva migración
dotnet ef migrations add <NombreMigracion> --project Prueba.Data --startup-project Prueba.WebApi

# Revertir la última migración
dotnet ef migrations remove --project Prueba.Data --startup-project Prueba.WebApi

# Ver el SQL que se generará
dotnet ef migrations script --project Prueba.Data --startup-project Prueba.WebApi

# Listar migraciones
dotnet ef migrations list --project Prueba.Data --startup-project Prueba.WebApi
```

### Compilación y Publicación

```bash
# Compilar el proyecto
dotnet build

# Publicar para producción
dotnet publish -c Release -o ./publish

# Ejecutar en modo Release
dotnet run --configuration Release --project Prueba.WebApi
```

## ?? Estructura de Carpetas

```
Prueba/
?
??? Prueba.WebApi/
?   ??? Controllers/         # Controladores de la API
?   ??? Program.cs          # Punto de entrada de la aplicación
?   ??? appsettings.json    # Configuración de la aplicación
?   ??? Prueba.WebApi.csproj
?
??? Prueba.Aplication/
?   ??? Services/           # Servicios de aplicación
?   ??? DTOs/               # Data Transfer Objects
?   ??? Interfaces/         # Interfaces de servicios
?   ??? Prueba.Aplication.csproj
?
??? Prueba.Data/
?   ??? Context/            # DbContext de Entity Framework
?   ??? Repository/         # Implementación de repositorios
?   ??? Config/             # Configuraciones de EF Core
?   ??? Prueba.Data.csproj
?
??? Prueba.Domain/
?   ??? Entities/           # Entidades del dominio
?   ??? Interfaces/         # Interfaces de repositorios
?   ??? Prueba.Domain.csproj
?
??? docker-compose.yml      # Configuración de Docker
??? README.md              # Este archivo
```

## ?? Configuración de Seguridad

> **?? IMPORTANTE**: La contraseña de SQL Server en `docker-compose.yml` es solo para desarrollo. 
> **NO** usar en producción. Cambiar las credenciales y usar secretos seguros en ambientes productivos.

## ?? Solución de Problemas

### Error al conectar con SQL Server

1. Verificar que el contenedor Docker esté en ejecución:
   ```bash
   docker ps
   ```

2. Verificar los logs del contenedor:
   ```bash
   docker logs sqlserver_inventario
   ```

3. Asegurar que el puerto 1433 no esté siendo usado por otra aplicación.

### Error en las migraciones de EF Core

1. Verificar que la cadena de conexión sea correcta
2. Asegurar que el proyecto de inicio sea `Prueba.WebApi`
3. Verificar que EF Core Tools esté instalado:
   ```bash
   dotnet tool list -g
   ```

### Puerto en uso

Si el puerto HTTPS está en uso, puede cambiar el puerto en `Prueba.WebApi/Properties/launchSettings.json`

## ?? Notas Adicionales

- Este proyecto utiliza C# 13.0 y .NET 9
- Se recomienda usar Visual Studio 2022 (v17.12 o superior) para mejor compatibilidad
- La API utiliza Swagger para documentación interactiva
- El proyecto sigue principios SOLID y Clean Architecture

## ?? Contribución

1. Fork el proyecto
2. Crear una rama feature (`git checkout -b feature/NuevaCaracteristica`)
3. Commit los cambios (`git commit -m 'Agregar nueva característica'`)
4. Push a la rama (`git push origin feature/NuevaCaracteristica`)
5. Crear un Pull Request

## ?? Licencia

[Especificar la licencia del proyecto]

## ?? Contacto

[Agregar información de contacto o enlaces relevantes]

---

**Última actualización**: [Fecha actual]
