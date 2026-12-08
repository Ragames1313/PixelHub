
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

public class Categoria
{
    [DefaultValue(1)]
    public int Id { get; set; }

    [Required]
    [StringLength(80)]
    [DefaultValue("Videojuegos")]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(300)]
    [DefaultValue("Juegos para diferentes plataformas")]
    public string? Descripcion { get; set; }

    // Evitamos que una categoría incluya todos sus productos
    // al serializar la respuesta JSON.
    [JsonIgnore]
    public List<Producto> Productos { get; set; } = new();
}
