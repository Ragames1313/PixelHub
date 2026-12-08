using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PixelHub.Contracts;
using PixelHub.Data;

namespace PixelHub.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductosController : ControllerBase
{
    private readonly PixelHubContext _context;

    public ProductosController(PixelHubContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Producto>>> GetProductos(
        [FromQuery] string? nombre,
        [FromQuery] int? categoriaId,
        [FromQuery] int? marcaId,
        [FromQuery] bool? disponible,
        [FromQuery] decimal? precioMin,
        [FromQuery] decimal? precioMax,
        [FromQuery] string? ordenarPor,
        [FromQuery] string? orden = "asc")
    {
        var query = _context.Productos
            .AsNoTracking()
            .Include(p => p.Categoria)
            .Include(p => p.Marca)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(nombre))
        {
            var nombreNormalizado = nombre.Trim();
            query = query.Where(p => p.Nombre.Contains(nombreNormalizado));
        }

        if (categoriaId.HasValue)
        {
            query = query.Where(p => p.CategoriaId == categoriaId.Value);
        }

        if (marcaId.HasValue)
        {
            query = query.Where(p => p.MarcaId == marcaId.Value);
        }

        if (disponible.HasValue)
        {
            query = query.Where(p => p.Disponible == disponible.Value);
        }

        if (precioMin.HasValue)
        {
            query = query.Where(p => p.Precio >= precioMin.Value);
        }

        if (precioMax.HasValue)
        {
            query = query.Where(p => p.Precio <= precioMax.Value);
        }

        var descendente = string.Equals(orden, "desc", StringComparison.OrdinalIgnoreCase);
        query = (ordenarPor ?? string.Empty).Trim().ToLowerInvariant() switch
        {
            "precio" => descendente ? query.OrderByDescending(p => p.Precio) : query.OrderBy(p => p.Precio),
            "fecha" => descendente ? query.OrderByDescending(p => p.FechaLanzamiento) : query.OrderBy(p => p.FechaLanzamiento),
            _ => descendente ? query.OrderByDescending(p => p.Nombre) : query.OrderBy(p => p.Nombre)
        };

        return await query.ToListAsync();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Producto>> GetProducto(int id)
    {
        var producto = await _context.Productos
            .AsNoTracking()
            .Include(p => p.Categoria)
            .Include(p => p.Marca)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (producto is null)
        {
            return NotFound();
        }

        return producto;
    }

    [HttpPost]
    public async Task<ActionResult<Producto>> PostProducto(ProductoRequest request)
    {
        var producto = new Producto
        {
            Nombre = request.Nombre,
            Descripcion = request.Descripcion,
            Precio = request.Precio,
            Stock = request.Stock,
            Disponible = request.Disponible,
            FechaLanzamiento = request.FechaLanzamiento,
            CategoriaId = request.CategoriaId,
            MarcaId = request.MarcaId
        };

        _context.Productos.Add(producto);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return BadRequest("CategoriaId o MarcaId no validos, o datos duplicados/restringidos.");
        }

        return CreatedAtAction(nameof(GetProducto), new { id = producto.Id }, producto);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> PutProducto(int id, ProductoRequest request)
    {
        var exists = await _context.Productos.AnyAsync(p => p.Id == id);
        if (!exists)
        {
            return NotFound();
        }

        var producto = new Producto
        {
            Id = id,
            Nombre = request.Nombre,
            Descripcion = request.Descripcion,
            Precio = request.Precio,
            Stock = request.Stock,
            Disponible = request.Disponible,
            FechaLanzamiento = request.FechaLanzamiento,
            CategoriaId = request.CategoriaId,
            MarcaId = request.MarcaId
        };

        _context.Entry(producto).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return BadRequest("CategoriaId o MarcaId no validos, o datos duplicados/restringidos.");
        }

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteProducto(int id)
    {
        var producto = await _context.Productos.FindAsync(id);
        if (producto is null)
        {
            return NotFound();
        }

        _context.Productos.Remove(producto);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
