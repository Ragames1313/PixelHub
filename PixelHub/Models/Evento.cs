public class Evento
{
    public string Nombre { get; set; }
    public string Tipo { get; set; }
    public decimal Duracion {get; set;}
    public decimal Precio { get; set; }

    public Evento(string nombre, string tipo, decimal duracion, decimal precio)
    {
        Nombre = nombre;
        Tipo = tipo;
        Duracion = duracion;
        Precio = precio;
    }

    public void Mostrar()
    {
        Console.WriteLine($"{Nombre}: {Tipo}: {Duracion}: {Precio:C}");
    }
}