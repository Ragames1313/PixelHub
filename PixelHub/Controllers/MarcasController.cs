using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PixelHub.Data;

namespace PixelHub.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MarcasController : ControllerBase
{
    private readonly PixelHubContext _context;

    public MarcasController(PixelHubContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Marca>>> GetMarcas()
    {
        return await _context.Marcas
            .AsNoTracking()
            .ToListAsync();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Marca>> GetMarca(int id)
    {
        var marca = await _context.Marcas
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == id);

        if (marca is null)
        {
            return NotFound();
        }

        return marca;
    }

    [HttpPost]
    public async Task<ActionResult<Marca>> PostMarca(Marca marca)
    {
        _context.Marcas.Add(marca);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return Conflict("Ya existe una marca con ese nombre.");
        }

        return CreatedAtAction(nameof(GetMarca), new { id = marca.Id }, marca);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> PutMarca(int id, Marca marca)
    {
        if (id != marca.Id)
        {
            return BadRequest("El id de la URL no coincide con el cuerpo.");
        }

        var exists = await _context.Marcas.AnyAsync(m => m.Id == id);
        if (!exists)
        {
            return NotFound();
        }

        _context.Entry(marca).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return Conflict("Ya existe una marca con ese nombre.");
        }

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteMarca(int id)
    {
        var marca = await _context.Marcas.FindAsync(id);
        if (marca is null)
        {
            return NotFound();
        }

        _context.Marcas.Remove(marca);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return Conflict("No se puede borrar la marca porque tiene productos asociados.");
        }

        return NoContent();
    }
}
