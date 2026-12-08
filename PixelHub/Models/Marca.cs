
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

public class Marca
{
    [DefaultValue(1)]
    public int Id { get; set; }

    [Required]
    [StringLength(80)]
    [DefaultValue("Nintendo")]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(80)]
    [DefaultValue("Japón")]
    public string? Pais { get; set; }

    // Evitamos que una marca incluya todos sus productos
    // al serializar la respuesta JSON.
    [JsonIgnore]
    public List<Producto> Productos { get; set; } = new();
}
