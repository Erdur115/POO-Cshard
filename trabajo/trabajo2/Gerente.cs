public class Gerente: Empleado
{
    public string departamento {get; set;}= "";


    public void  MostrarInformacion()
    {
        Console.WriteLine($"nombre: {nombre}");
        Console.WriteLine($"edad: {edad}");
        Console.WriteLine($"departamento: {departamento}");
    }
}