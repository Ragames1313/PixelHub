using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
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
        [FromQuery] int? categoriaId,
        [FromQuery] int? marcaId,
        [FromQuery] bool? disponible,
        [FromQuery] decimal? precioMin,
        [FromQuery] decimal? precioMax,
        [FromQuery] string? orderBy = "id",
        [FromQuery] string? orderDir = "asc")
    {
        IQueryable<Producto> query = _context.Productos.AsNoTracking();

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

        var normalizedOrderBy = (orderBy ?? "id").Trim().ToLowerInvariant();
        var desc = string.Equals(orderDir, "desc", StringComparison.OrdinalIgnoreCase);

        query = normalizedOrderBy switch
        {
            "nombre" => desc ? query.OrderByDescending(p => p.Nombre) : query.OrderBy(p => p.Nombre),
            "precio" => desc ? query.OrderByDescending(p => p.Precio) : query.OrderBy(p => p.Precio),
            "stock" => desc ? query.OrderByDescending(p => p.Stock) : query.OrderBy(p => p.Stock),
            _ => desc ? query.OrderByDescending(p => p.Id) : query.OrderBy(p => p.Id)
        };

        var productos = await query.ToListAsync();
        return Ok(productos);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Producto>> GetProducto(int id)
    {
        var producto = await _context.Productos
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id);

        if (producto is null)
        {
            return NotFound();
        }

        return Ok(producto);
    }

    [HttpPost]
    public async Task<ActionResult<Producto>> CreateProducto([FromBody] Producto producto)
    {
        _context.Productos.Add(producto);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetProducto), new { id = producto.Id }, producto);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateProducto(int id, [FromBody] Producto producto)
    {
        if (id != producto.Id)
        {
            return BadRequest("El id de la URL no coincide con el id del producto.");
        }

        var exists = await _context.Productos.AnyAsync(p => p.Id == id);
        if (!exists)
        {
            return NotFound();
        }

        _context.Entry(producto).State = EntityState.Modified;
        await _context.SaveChangesAsync();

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
