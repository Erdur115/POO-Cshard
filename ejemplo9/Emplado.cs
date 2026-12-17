


public class Empleado
{
    public string Nombre { get; set; }
    public int NumeroEmpleado { get; set; }

    // Campo privado para proteger el salario
    private double salario;

    // Propiedad pública para consultar y modificar el salario
    public double Salario
    {
        get { return salario; }
        set { salario = value; }
    }

    // Método virtual para mostrar la información
    public virtual void MostrarInformacion()
    {
        Console.WriteLine("Nombre: " + Nombre);
        Console.WriteLine("Numero de empleado: " + NumeroEmpleado);
        Console.WriteLine("Salario mensual: $" + Salario);
    }
}
