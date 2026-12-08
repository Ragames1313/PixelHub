# PixelHub

API REST para gestionar una tienda de videojuegos, juegos de mesa, figuras, merchandising y eventos para la comunidad.

## Objetivo

PixelHub permite administrar productos, categorías, marcas, clientes, eventos e inscripciones. La solución utiliza ASP.NET Core Web API, Entity Framework Core y SQL Server.

## Tecnologías

- C# y ASP.NET Core 8
- Entity Framework Core 8
- SQL Server 2022
- Docker y Docker Compose
- Postman
- HTML, CSS, JavaScript y Nginx para el cliente web

## Modelo de datos

- Producto pertenece a una Categoria y a una Marca.
- Categoria tiene muchos Productos.
- Marca tiene muchos Productos.
- Cliente tiene muchas InscripcionesEvento.
- Evento tiene muchas InscripcionesEvento.
- InscripcionEvento relaciona un Cliente con un Evento.

## Requisitos

- .NET SDK 8 para desarrollo local.
- Docker Desktop con Docker Compose.
- Cuenta de Docker Hub para descargar la imagen de la API.

## Ejecutar en local

1. Restaurar herramientas: `dotnet tool restore`.
2. Restaurar paquetes: `dotnet restore PixelHub/PixelHub.csproj`.
3. Compilar: `dotnet build PixelHub/PixelHub.csproj`.
4. Ejecutar con LocalDB: `dotnet run --project PixelHub/PixelHub.csproj --launch-profile http`.
5. Abrir Swagger: `http://localhost:5271/swagger`.

La ejecución local necesita SQL Server LocalDB. En Docker se utiliza el servicio SQL Server definido en Compose.

## Ejecutar con Docker Compose

1. Copiar `.env.example` a `.env`.
2. Editar `.env` con los puertos reales de San Valero, el usuario Docker Hub y una contraseña fuerte de SQL Server.
3. Descargar la API publicada: `docker compose pull api`.
4. Arrancar todos los servicios: `docker compose up -d`.
5. Abrir el cliente: `http://localhost:8080` (o el puerto configurado en `CLIENT_PORT`).
6. Consultar la API en `http://localhost:API_PORT`.

El puerto anfitrión de la API son las cuatro últimas cifras del usuario de San Valero. El puerto anfitrión de SQL Server son esas cuatro cifras invertidas. Los puertos internos permanecen en 8080 (API) y 1433 (SQL Server).

## Endpoints principales

- `/api/productos`
- `/api/categorias`
- `/api/marcas`
- `/api/clientes`
- `/api/eventos`
- `/api/inscripcionesEvento`
- `/api/estadisticas/productos`
- `/api/estadisticas/eventos`

Los controladores CRUD admiten GET, GET por ID, POST, PUT y DELETE. Productos y eventos permiten filtros y ordenaciones. Las rutas relacionadas se describen en la colección Postman.

## Postman

La colección está en `postman/PixelHub.postman_collection.json`.

## Imagen Docker

`ragames131313/pixelhub-api:1.0`

## Seguridad y configuración

El archivo `.env` contiene la contraseña local de SQL Server y no debe subirse al repositorio. Solo se versiona `.env.example`, sin secretos reales.