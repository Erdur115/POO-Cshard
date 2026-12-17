public class Vehiculo
{
    public string Marca{ get; set;}
    public string Modelo{ get; set;}
    public int YearFabrication{ get; set;}

public void Encender()
{
    Console.WriteLine("El vehiculo esta encendido");

}
public void Apagar()
    {
        Console.WriteLine("El vehiculo esta apagado");
    }
    public void Acelerar()
    {
        Console.WriteLine("El vehiculo esta acelerando");
    }
}
