public class Marca
{
    public string Nombre { get; set; }
    public decimal Precio { get; set; }

    public Marca(string nombre, decimal precio)
    {
        Nombre = nombre;
    }

    public void Mostrar()
    {
        Console.WriteLine($"{Nombre}:");
    }
}