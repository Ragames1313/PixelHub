using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PixelHub.Contracts;
using PixelHub.Data;

namespace PixelHub.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClientesController : ControllerBase
{
    private readonly PixelHubContext _context;

    public ClientesController(PixelHubContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Cliente>>> GetClientes()
    {
        return await _context.Clientes
            .AsNoTracking()
            .ToListAsync();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Cliente>> GetCliente(int id)
    {
        var cliente = await _context.Clientes
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);

        if (cliente is null)
        {
            return NotFound();
        }

        return cliente;
    }

    [HttpGet("{id:int}/inscripciones")]
public async Task<ActionResult<IEnumerable<InscripcionEvento>>> GetInscripcionesDeCliente(int id)
{
    var clienteExiste = await _context.Clientes.AnyAsync(c => c.Id == id);

    if (!clienteExiste)
    {
        return NotFound();
    }

    var inscripciones = await _context.InscripcionesEvento
        .AsNoTracking()
        .Where(i => i.ClienteId == id)
        .Include(i => i.Evento)
        .ToListAsync();

    return inscripciones;
}

    [HttpPost]
    public async Task<ActionResult<Cliente>> PostCliente(ClienteRequest request)
    {
        var cliente = new Cliente
        {
            Nombre = request.Nombre,
            Email = request.Email,
            FechaRegistro = request.FechaRegistro,
            Activo = request.Activo
        };

        _context.Clientes.Add(cliente);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return Conflict("Ya existe un cliente con ese email.");
        }

        return CreatedAtAction(nameof(GetCliente), new { id = cliente.Id }, cliente);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> PutCliente(int id, ClienteRequest request)
    {
        var exists = await _context.Clientes.AnyAsync(c => c.Id == id);
        if (!exists)
        {
            return NotFound();
        }

        var cliente = new Cliente
        {
            Id = id,
            Nombre = request.Nombre,
            Email = request.Email,
            FechaRegistro = request.FechaRegistro,
            Activo = request.Activo
        };

        _context.Entry(cliente).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return Conflict("Ya existe un cliente con ese email.");
        }

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteCliente(int id)
    {
        var cliente = await _context.Clientes.FindAsync(id);
        if (cliente is null)
        {
            return NotFound();
        }

        _context.Clientes.Remove(cliente);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
