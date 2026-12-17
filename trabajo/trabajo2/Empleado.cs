public class Empleado
{
    //atributos public
    public string nombre {get; set;} = "";

    public int edad {get; set;}
// mwtodo para mostrar informacion
    public void MostrarInformacion()
    {
        Console.WriteLine($"nombre: {nombre}");
        Console.WriteLine($"edad: {edad}");
    }
}