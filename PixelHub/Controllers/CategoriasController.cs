using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PixelHub.Contracts;
using PixelHub.Data;

namespace PixelHub.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriasController : ControllerBase
{
    private readonly PixelHubContext _context;

    public CategoriasController(PixelHubContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Categoria>>> GetCategorias()
    {
        return await _context.Categorias
            .AsNoTracking()
            .ToListAsync();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Categoria>> GetCategoria(int id)
    {
        var categoria = await _context.Categorias
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);

        if (categoria is null)
        {
            return NotFound();
        }

        return categoria;
    }

    [HttpGet("{id:int}/productos")]
public async Task<ActionResult<IEnumerable<Producto>>> GetProductosDeCategoria(int id)
{
    var categoriaExiste = await _context.Categorias.AnyAsync(c => c.Id == id);

    if (!categoriaExiste)
    {
        return NotFound();
    }

    var productos = await _context.Productos
        .AsNoTracking()
        .Where(p => p.CategoriaId == id)
        .Include(p => p.Marca)
        .ToListAsync();

    return productos;
}

    [HttpPost]
    public async Task<ActionResult<Categoria>> PostCategoria(CategoriaRequest request)
    {
        var categoria = new Categoria
        {
            Nombre = request.Nombre,
            Descripcion = request.Descripcion
        };

        _context.Categorias.Add(categoria);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return Conflict("Ya existe una categoria con ese nombre.");
        }

        return CreatedAtAction(nameof(GetCategoria), new { id = categoria.Id }, categoria);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> PutCategoria(int id, CategoriaRequest request)
    {
        var exists = await _context.Categorias.AnyAsync(c => c.Id == id);
        if (!exists)
        {
            return NotFound();
        }

        var categoria = new Categoria
        {
            Id = id,
            Nombre = request.Nombre,
            Descripcion = request.Descripcion
        };

        _context.Entry(categoria).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return Conflict("Ya existe una categoria con ese nombre.");
        }

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteCategoria(int id)
    {
        var categoria = await _context.Categorias.FindAsync(id);
        if (categoria is null)
        {
            return NotFound();
        }

        _context.Categorias.Remove(categoria);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return Conflict("No se puede borrar la categoria porque tiene productos asociados.");
        }

        return NoContent();
    }
}
