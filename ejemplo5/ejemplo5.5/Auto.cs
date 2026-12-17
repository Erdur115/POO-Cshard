public class Auto : Vehiculo
{
    public int puertas{get; set;}
    public string TipoAuto{ get; set;}


public void AbrirPuertas()
    {
        Console.WriteLine("Puertas abiertas");
    }
    public void CerrarPuertas()
    {
        Console.WriteLine("Puertas cerradas");
    }   
}
