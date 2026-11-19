public class InscripcionEvento
{
    public string Nombre { get; set; }
    public decimal Precio { get; set; }

    public InscripcionEvento(string nombre, decimal precio)
    {
        Nombre = nombre;
        Precio = precio;
    }

    public void Mostrar()
    {
        Console.WriteLine($"{Nombre}: {Precio:C}");
    }
}