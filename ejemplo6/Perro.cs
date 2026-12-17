// clase hija
public class Perro : Animal
{
    //atributos
    public string Raza {get; set;}= "";
    // metodo
    public void MostrarRaza()
    {
        Console.WriteLine($"Raza: {Raza}");
    }

}