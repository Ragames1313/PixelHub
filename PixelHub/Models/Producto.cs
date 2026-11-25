using System.ComponentModel.DataAnnotations;

public class Producto
{
    public int Id { get; set; }

    [Required]
    [StringLength(120)]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Descripcion { get; set; }

    [Range(typeof(decimal), "0.01", "999999.99")]
    public decimal Precio { get; set; }

    [Range(0, int.MaxValue)]
    public int Stock { get; set; }

    public bool Disponible { get; set; } = true;

    public DateTime FechaLanzamiento { get; set; }

    [Range(1, int.MaxValue)]
    public int CategoriaId { get; set; }

    [Range(1, int.MaxValue)]
    public int MarcaId { get; set; }

    public Categoria? Categoria { get; set; }

    public Marca? Marca { get; set; }
}