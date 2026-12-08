
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

public class Producto
{
    [DefaultValue(1)]
    public int Id { get; set; }

    [Required]
    [StringLength(120)]
    [DefaultValue("The Legend of Zelda: Tears of the Kingdom")]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(500)]
    [DefaultValue("Aventura de mundo abierto para Nintendo Switch")]
    public string? Descripcion { get; set; }

    [Range(typeof(decimal), "0.01", "999999.99")]
    [DefaultValue(typeof(decimal), "59.99")]
    public decimal Precio { get; set; }

    [Range(0, int.MaxValue)]
    [DefaultValue(15)]
    public int Stock { get; set; }

    [DefaultValue(true)]
    public bool Disponible { get; set; } = true;

    [DefaultValue(typeof(DateTime), "2023-05-12T00:00:00")]
    public DateTime FechaLanzamiento { get; set; }

    [Range(1, int.MaxValue)]
    [DefaultValue(1)]
    public int CategoriaId { get; set; }

    [Range(1, int.MaxValue)]
    [DefaultValue(1)]
    public int MarcaId { get; set; }

    // Evitamos incluir los objetos relacionados en el JSON.
    [JsonIgnore]
    public Categoria? Categoria { get; set; }

    [JsonIgnore]
    public Marca? Marca { get; set; }
}
