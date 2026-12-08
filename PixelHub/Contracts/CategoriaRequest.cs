using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace PixelHub.Contracts;

public class CategoriaRequest
{
    [Required]
    [StringLength(80)]
    [DefaultValue("Videojuegos")]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(300)]
    [DefaultValue("Juegos para diferentes plataformas")]
    public string? Descripcion { get; set; }
}
