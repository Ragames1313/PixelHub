using System.ComponentModel.DataAnnotations;

public class InscripcionEvento
{
    public int Id { get; set; }

    public DateTime FechaInscripcion { get; set; } = DateTime.UtcNow;

    public bool Confirmada { get; set; } = false;

    [Range(1, int.MaxValue)]
    public int ClienteId { get; set; }

    [Range(1, int.MaxValue)]
    public int EventoId { get; set; }

    public Cliente? Cliente { get; set; }

    public Evento? Evento { get; set; }
}