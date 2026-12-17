public class Estudiante
{
    // atributos
    private string nombre;
    private double calificacion;



    public string Nombre
    {
        get{ return nombre;}
        set{nombre = value;}
    }
    public double Calificacion
    {
        get{return calificacion;}
        set
        {
            if (value >= 0 && value <= 100)
            {
                calificacion = value;
            }

        }
    }
}