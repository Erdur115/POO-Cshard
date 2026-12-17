public class Producto
{
    private string nombre;
    private double precio;

    public Producto (string nombreInicial , double precioInicial)
    {
        nombre = nombreInicial;
        precio = precioInicial;

    }
    public string Nombre
    {
        get{return nombre;}
        set {nombre = value;}

    }
    public double Precio
    {
        get { return precio;}
        set
        {
            if(value >= 0)
            {
                precio = value;
            }
            else
            {
                Console.WriteLine("El precio no puede ser negativo");
            }

        }
    }
}