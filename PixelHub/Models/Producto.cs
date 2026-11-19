public class Producto
{
    public string Nombre { get; set; }
    public string Tipo { get; set; }
    public decimal Precio { get; set; }
    

    public Producto(string nombre, string tipo, decimal precio)
    {
        Nombre = nombre;
        Tipo = tipo;
        Precio = precio;
    }

    public void Mostrar()
    {
        Console.WriteLine($"{Nombre}: {Tipo}: {Precio:C}");
    }
}