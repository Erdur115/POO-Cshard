

public class Estudiante
{
    private string nombre;
    private double calificacion;
    
    public Estudiante(string nombreInicial, double calificacionInicial)
    {
        Nombre = nombreInicial;
        Calificacion= calificacionInicial;

}
    public string Nombre
    {
        get{return nombre;}
        set
        {
            if (!string.IsNullOrEmpty(value))
            {
                nombre = value;
            }
            else
            {
                Console.WriteLine ("El nombre no puede estar vacio");

            }
        }
       
    }
      public double Calificacion
    {
        get {return calificacion;}

        set
        {
            if(value >= 0 && value <= 100)
            {
                calificacion = value;
            }
            else
            {
                Console.WriteLine("La calificaion debe estar entre 0 y 100");
            }
        }
    }
}