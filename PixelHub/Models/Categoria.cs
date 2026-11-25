using System.ComponentModel.DataAnnotations;

public class Categoria
{
    public int Id { get; set; }

    [Required]
    [StringLength(80)]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(300)]
    public string? Descripcion { get; set; }

    public List<Producto> Productos { get; set; } = new();
}