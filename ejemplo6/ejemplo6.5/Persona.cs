public class Persona
{
    public string Nombre { get; set; } = "";
    public int Edad { get; set; } = 0;
    public void MostrarInformacion()
    {
        Console.WriteLine($"Nombre: {Nombre}, Edad: {Edad}");
    }
}