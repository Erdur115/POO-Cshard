// clase padre
public class Animal
{
    //atributos
    public string Nombre { get; set;} = "";
    public int Edad {get; set;}
    
    // metodo 
    public void MostrarInformacion()
    {
        Console.WriteLine($"Nombre: {Nombre}");
        Console.WriteLine($"Edad: {Edad}");
    }
}