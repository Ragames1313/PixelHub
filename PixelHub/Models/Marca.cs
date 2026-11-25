using System.ComponentModel.DataAnnotations;

public class Marca
{
    public int Id { get; set; }

    [Required]
    [StringLength(80)]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(80)]
    public string? Pais { get; set; }

    public List<Producto> Productos { get; set; } = new();
}