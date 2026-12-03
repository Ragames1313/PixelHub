using Microsoft.EntityFrameworkCore;

namespace PixelHub.Data;

public static class DbInitializer
{
    public static async Task SeedAsync(PixelHubContext context)
    {
        await context.Database.MigrateAsync();

        if (await context.Categorias.AnyAsync() ||
            await context.Marcas.AnyAsync() ||
            await context.Productos.AnyAsync() ||
            await context.Clientes.AnyAsync() ||
            await context.Eventos.AnyAsync() ||
            await context.InscripcionesEvento.AnyAsync())
        {
            return;
        }

        var categorias = new List<Categoria>
        {
            new() { Nombre = "Videojuegos", Descripcion = "Juegos para consola y PC" },
            new() { Nombre = "Juegos de mesa", Descripcion = "Juegos de tablero y party games" },
            new() { Nombre = "Coleccionables", Descripcion = "Figuras, artbooks y merchandising" }
        };

        var marcas = new List<Marca>
        {
            new() { Nombre = "Nintendo", Pais = "Japon" },
            new() { Nombre = "Sony", Pais = "Japon" },
            new() { Nombre = "Bandai", Pais = "Japon" }
        };

        context.Categorias.AddRange(categorias);
        context.Marcas.AddRange(marcas);
        await context.SaveChangesAsync();

        var productos = new List<Producto>
        {
            new()
            {
                Nombre = "The Legend of Zelda: Tears of the Kingdom",
                Descripcion = "Aventura para Nintendo Switch",
                Precio = 69.99m,
                Stock = 12,
                Disponible = true,
                FechaLanzamiento = new DateTime(2023, 5, 12),
                CategoriaId = categorias[0].Id,
                MarcaId = marcas[0].Id
            },
            new()
            {
                Nombre = "PlayStation 5 DualSense",
                Descripcion = "Mando inalambrico oficial",
                Precio = 74.95m,
                Stock = 20,
                Disponible = true,
                FechaLanzamiento = new DateTime(2020, 11, 12),
                CategoriaId = categorias[2].Id,
                MarcaId = marcas[1].Id
            },
            new()
            {
                Nombre = "Figura Dragon Ball Goku",
                Descripcion = "Figura coleccionable 18 cm",
                Precio = 39.90m,
                Stock = 8,
                Disponible = true,
                FechaLanzamiento = new DateTime(2022, 9, 1),
                CategoriaId = categorias[2].Id,
                MarcaId = marcas[2].Id
            }
        };

        var clientes = new List<Cliente>
        {
            new() { Nombre = "Ana Perez", Email = "ana@pixelhub.dev", FechaRegistro = DateTime.UtcNow.AddDays(-20), Activo = true },
            new() { Nombre = "Carlos Martin", Email = "carlos@pixelhub.dev", FechaRegistro = DateTime.UtcNow.AddDays(-8), Activo = true }
        };

        var eventos = new List<Evento>
        {
            new()
            {
                Nombre = "Torneo Mario Kart",
                Descripcion = "Competicion local para 16 jugadores",
                Fecha = DateTime.UtcNow.AddDays(10),
                Ubicacion = "PixelHub Zaragoza",
                PrecioInscripcion = 5m,
                Aforo = 16,
                Activo = true
            },
            new()
            {
                Nombre = "Tarde de juegos de mesa",
                Descripcion = "Sesion abierta para probar novedades",
                Fecha = DateTime.UtcNow.AddDays(15),
                Ubicacion = "PixelHub Zaragoza",
                PrecioInscripcion = 0m,
                Aforo = 24,
                Activo = true
            }
        };

        context.Productos.AddRange(productos);
        context.Clientes.AddRange(clientes);
        context.Eventos.AddRange(eventos);
        await context.SaveChangesAsync();

        var inscripciones = new List<InscripcionEvento>
        {
            new()
            {
                ClienteId = clientes[0].Id,
                EventoId = eventos[0].Id,
                FechaInscripcion = DateTime.UtcNow.AddDays(-2),
                Confirmada = true
            },
            new()
            {
                ClienteId = clientes[1].Id,
                EventoId = eventos[1].Id,
                FechaInscripcion = DateTime.UtcNow.AddDays(-1),
                Confirmada = true
            }
        };

        context.InscripcionesEvento.AddRange(inscripciones);
        await context.SaveChangesAsync();
    }
}
