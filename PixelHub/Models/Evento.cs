using System.ComponentModel.DataAnnotations;

public class Evento
{
    public int Id { get; set; }

    [Required]
    [StringLength(120)]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Descripcion { get; set; }

    public DateTime Fecha { get; set; }

    [Required]
    [StringLength(150)]
    public string Ubicacion { get; set; } = string.Empty;

    [Range(typeof(decimal), "0", "999999.99")]
    public decimal PrecioInscripcion { get; set; }

    [Range(1, 5000)]
    public int Aforo { get; set; }

    public bool Activo { get; set; } = true;

    public List<InscripcionEvento> InscripcionesEvento { get; set; } = new();
}