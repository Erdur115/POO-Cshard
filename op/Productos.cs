public class Productos
{
    //Atributos
    private string nombre;
    private double precio;
//constructores
public Productos (string nombreInicial, double precioInicial)
    {
        nombre = nombreInicial;
        precio = precioInicial;
    }
    
// determinamos el set y get
public string Nombre
    {
        get{return nombre; }
        set{nombre = value;}
    }
    public double Precio
    {
        get{return precio; }
        set
        {
            if(value > 0)
            {
                precio = value;
            }
            else
            {
                Console.WriteLine("El precio debe ser Positivo");
            }
        }
    }
    
        
}
