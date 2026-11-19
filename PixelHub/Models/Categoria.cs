public class Categoria
{
    public string Nombre { get; set; }
    public decimal Precio { get; set; }

    public Categoria(string nombre, decimal precio)
    {
        Nombre = nombre;
        Tipo = tipo;
        
        Precio = precio;
    }

    public void Mostrar()
    {
        Console.WriteLine($"{Nombre}: {Precio:C}");
    }
}