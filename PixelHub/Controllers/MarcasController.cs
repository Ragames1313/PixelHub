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
        var marcas = await _context.Marcas
            .AsNoTracking()
            .OrderBy(m => m.Id)
            .ToListAsync();

        return Ok(marcas);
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

        return Ok(marca);
    }

    [HttpPost]
    public async Task<ActionResult<Marca>> CreateMarca([FromBody] Marca marca)
    {
        _context.Marcas.Add(marca);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetMarca), new { id = marca.Id }, marca);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateMarca(int id, [FromBody] Marca marca)
    {
        if (id != marca.Id)
        {
            return BadRequest("El id de la URL no coincide con el id de la marca.");
        }

        var exists = await _context.Marcas.AnyAsync(m => m.Id == id);
        if (!exists)
        {
            return NotFound();
        }

        _context.Entry(marca).State = EntityState.Modified;
        await _context.SaveChangesAsync();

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
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
