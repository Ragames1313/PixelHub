using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PixelHub.Contracts;
using PixelHub.Data;

namespace PixelHub.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EventosController : ControllerBase
{
    private readonly PixelHubContext _context;

    public EventosController(PixelHubContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Evento>>> GetEventos(
        [FromQuery] string? nombre,
        [FromQuery] bool? activo,
        [FromQuery] DateTime? fechaDesde,
        [FromQuery] DateTime? fechaHasta,
        [FromQuery] decimal? precioMin,
        [FromQuery] decimal? precioMax,
        [FromQuery] string? ordenarPor,
        [FromQuery] string? orden = "asc")
    {
        var query = _context.Eventos
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(nombre))
        {
            var nombreNormalizado = nombre.Trim();
            query = query.Where(e => e.Nombre.Contains(nombreNormalizado));
        }

        if (activo.HasValue)
        {
            query = query.Where(e => e.Activo == activo.Value);
        }

        if (fechaDesde.HasValue)
        {
            query = query.Where(e => e.Fecha >= fechaDesde.Value);
        }

        if (fechaHasta.HasValue)
        {
            query = query.Where(e => e.Fecha <= fechaHasta.Value);
        }

        if (precioMin.HasValue)
        {
            query = query.Where(e => e.PrecioInscripcion >= precioMin.Value);
        }

        if (precioMax.HasValue)
        {
            query = query.Where(e => e.PrecioInscripcion <= precioMax.Value);
        }

        var descendente = string.Equals(orden, "desc", StringComparison.OrdinalIgnoreCase);
        query = (ordenarPor ?? string.Empty).Trim().ToLowerInvariant() switch
        {
            "fecha" => descendente ? query.OrderByDescending(e => e.Fecha) : query.OrderBy(e => e.Fecha),
            "precio" => descendente ? query.OrderByDescending(e => e.PrecioInscripcion) : query.OrderBy(e => e.PrecioInscripcion),
            "aforo" => descendente ? query.OrderByDescending(e => e.Aforo) : query.OrderBy(e => e.Aforo),
            _ => descendente ? query.OrderByDescending(e => e.Nombre) : query.OrderBy(e => e.Nombre)
        };

        return await query.ToListAsync();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Evento>> GetEvento(int id)
    {
        var evento = await _context.Eventos
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == id);

        if (evento is null)
        {
            return NotFound();
        }

        return evento;
    }

    [HttpGet("{id:int}/inscripciones")]
public async Task<ActionResult<IEnumerable<InscripcionEvento>>> GetInscripcionesDeEvento(int id)
{
    var eventoExiste = await _context.Eventos.AnyAsync(e => e.Id == id);

    if (!eventoExiste)
    {
        return NotFound();
    }

    var inscripciones = await _context.InscripcionesEvento
        .AsNoTracking()
        .Where(i => i.EventoId == id)
        .Include(i => i.Cliente)
        .ToListAsync();

    return inscripciones;
}

    [HttpPost]
    public async Task<ActionResult<Evento>> PostEvento(EventoRequest request)
    {
        var evento = new Evento
        {
            Nombre = request.Nombre,
            Descripcion = request.Descripcion,
            Fecha = request.Fecha,
            Ubicacion = request.Ubicacion,
            PrecioInscripcion = request.PrecioInscripcion,
            Aforo = request.Aforo,
            Activo = request.Activo
        };

        _context.Eventos.Add(evento);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetEvento), new { id = evento.Id }, evento);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> PutEvento(int id, EventoRequest request)
    {
        var exists = await _context.Eventos.AnyAsync(e => e.Id == id);
        if (!exists)
        {
            return NotFound();
        }

        var evento = new Evento
        {
            Id = id,
            Nombre = request.Nombre,
            Descripcion = request.Descripcion,
            Fecha = request.Fecha,
            Ubicacion = request.Ubicacion,
            PrecioInscripcion = request.PrecioInscripcion,
            Aforo = request.Aforo,
            Activo = request.Activo
        };

        _context.Entry(evento).State = EntityState.Modified;
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteEvento(int id)
    {
        var evento = await _context.Eventos.FindAsync(id);
        if (evento is null)
        {
            return NotFound();
        }

        _context.Eventos.Remove(evento);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
