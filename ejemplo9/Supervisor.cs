


public class Supervisor : Empleado
{
    public string Departamento { get; set; }

    // Sobrescribe el método de la clase Empleado
    public override void MostrarInformacion()
    {
        base.MostrarInformacion();
        Console.WriteLine("Departamento: " + Departamento);
    }
}
