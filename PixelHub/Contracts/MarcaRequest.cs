using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace PixelHub.Contracts;

public class MarcaRequest
{
    [Required]
    [StringLength(80)]
    [DefaultValue("Nintendo")]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(80)]
    [DefaultValue("Japón")]
    public string? Pais { get; set; }
}
