using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PixelHub.Data;

namespace PixelHub.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EstadisticasController : ControllerBase
{
    private readonly PixelHubContext _context;

    public EstadisticasController(PixelHubContext context)
    {
        _context = context;
    }

    // GET: api/estadisticas/productos
    [HttpGet("productos")]
    public async Task<IActionResult> GetEstadisticasProductos()
    {
        var totalProductos = await _context.Productos.CountAsync();
        var productosDisponibles = await _context.Productos
            .CountAsync(p => p.Disponible);

        var stockTotal = await _context.Productos
            .SumAsync(p => (int?)p.Stock) ?? 0;

        var precioMedio = await _context.Productos
            .AverageAsync(p => (decimal?)p.Precio) ?? 0m;

        var precioMaximo = await _context.Productos
            .MaxAsync(p => (decimal?)p.Precio) ?? 0m;

        var precioMinimo = await _context.Productos
            .MinAsync(p => (decimal?)p.Precio) ?? 0m;

        return Ok(new
        {
            totalProductos,
            productosDisponibles,
            stockTotal,
            precioMedio,
            precioMaximo,
            precioMinimo
        });
    }

    // GET: api/estadisticas/eventos
    [HttpGet("eventos")]
    public async Task<IActionResult> GetEstadisticasEventos()
    {
        var totalEventos = await _context.Eventos.CountAsync();
        var eventosActivos = await _context.Eventos
            .CountAsync(e => e.Activo);

        var totalInscripciones = await _context.InscripcionesEvento.CountAsync();
        var inscripcionesConfirmadas = await _context.InscripcionesEvento
            .CountAsync(i => i.Confirmada);

        var inscripcionesPorEvento = await _context.Eventos
            .AsNoTracking()
            .Select(e => new
            {
                eventoId = e.Id,
                nombre = e.Nombre,
                totalInscripciones = e.InscripcionesEvento.Count
            })
            .OrderByDescending(e => e.totalInscripciones)
            .ThenBy(e => e.nombre)
            .ToListAsync();

        return Ok(new
        {
            totalEventos,
            eventosActivos,
            totalInscripciones,
            inscripcionesConfirmadas,
            inscripcionesPorEvento
        });
    }
}