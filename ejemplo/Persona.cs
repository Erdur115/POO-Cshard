public class Persona
{
    private string nombre;
    private int edad;

public Persona (string nombreInicial, int edadInicial)
    {
        nombre = nombreInicial;
        edad= edadInicial;
    }
public string Nombre
    {
        get{return nombre; }
        set{nombre = value;}
    }
    public int Edad
    {
        get{return edad; }
        set
        {
            
            if(value > 0)
            {
                edad = value;
            }
            else
            {
                Console.WriteLine("La edad debe ser mayor que 0");
            }
    }
}
}