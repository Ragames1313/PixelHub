using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PixelHub.Contracts;
using PixelHub.Data;

namespace PixelHub.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InscripcionesEventoController : ControllerBase
{
    private readonly PixelHubContext _context;

    public InscripcionesEventoController(PixelHubContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<InscripcionEvento>>> GetInscripcionesEvento()
    {
        return await _context.InscripcionesEvento
            .AsNoTracking()
            .Include(i => i.Cliente)
            .Include(i => i.Evento)
            .ToListAsync();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<InscripcionEvento>> GetInscripcionEvento(int id)
    {
        var inscripcion = await _context.InscripcionesEvento
            .AsNoTracking()
            .Include(i => i.Cliente)
            .Include(i => i.Evento)
            .FirstOrDefaultAsync(i => i.Id == id);

        if (inscripcion is null)
        {
            return NotFound();
        }

        return inscripcion;
    }

    [HttpPost]
    public async Task<ActionResult<InscripcionEvento>> PostInscripcionEvento(InscripcionEventoRequest request)
    {
        var inscripcionEvento = new InscripcionEvento
        {
            FechaInscripcion = request.FechaInscripcion,
            Confirmada = request.Confirmada,
            ClienteId = request.ClienteId,
            EventoId = request.EventoId
        };

        _context.InscripcionesEvento.Add(inscripcionEvento);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return BadRequest("ClienteId/EventoId no validos o inscripcion duplicada.");
        }

        return CreatedAtAction(nameof(GetInscripcionEvento), new { id = inscripcionEvento.Id }, inscripcionEvento);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> PutInscripcionEvento(int id, InscripcionEventoRequest request)
    {
        var exists = await _context.InscripcionesEvento.AnyAsync(i => i.Id == id);
        if (!exists)
        {
            return NotFound();
        }

        var inscripcionEvento = new InscripcionEvento
        {
            Id = id,
            FechaInscripcion = request.FechaInscripcion,
            Confirmada = request.Confirmada,
            ClienteId = request.ClienteId,
            EventoId = request.EventoId
        };

        _context.Entry(inscripcionEvento).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return BadRequest("ClienteId/EventoId no validos o inscripcion duplicada.");
        }

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteInscripcionEvento(int id)
    {
        var inscripcionEvento = await _context.InscripcionesEvento.FindAsync(id);
        if (inscripcionEvento is null)
        {
            return NotFound();
        }

        _context.InscripcionesEvento.Remove(inscripcionEvento);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
