public class Cliente
{
    public string Nombre { get; set; }
    public decimal Precio { get; set; }

    public Cliente(string nombre, string usuario)
    {
        Nombre = nombre;
        Usuario = usuario;
    }

    public void Mostrar()
    {
        Console.WriteLine($"{Nombre}: {Usuario}");
    }
}