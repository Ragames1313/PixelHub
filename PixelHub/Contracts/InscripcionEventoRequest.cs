using System.ComponentModel.DataAnnotations;

namespace PixelHub.Contracts;

public class InscripcionEventoRequest
{
    public DateTime FechaInscripcion { get; set; } = DateTime.UtcNow;

    public bool Confirmada { get; set; } = false;

    [Range(1, int.MaxValue)]
    public int ClienteId { get; set; }

    [Range(1, int.MaxValue)]
    public int EventoId { get; set; }
}
