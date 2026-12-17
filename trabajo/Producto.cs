

public class Producto
{
    // atributos privados
    private string nombre;
    private double precio;
    
    //contructor
    public Producto (string nombreInicial, double precioInicial)
    {
        Nombre = nombreInicial;
        Precio = precioInicial;

}
//Inicializacion de propiedades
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
      public double Precio
    {
        get {return precio;}

        set
        {
            if(value > 0)
            {
                precio = value;
            }
            else
            {
                Console.WriteLine("El precio debe ser un valor positivo");
            }
        }
    }
}