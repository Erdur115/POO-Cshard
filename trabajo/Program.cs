using System;
namespace trabajo{

    internal class Program{

    
    

    static void Main(string[] args)
    {
       //contructor
        Producto producto1 = new Producto("libro", 15.99);
        //mostrar info
        Console.WriteLine("nombre:"+ producto1.Nombre);
        Console.WriteLine("Precio:"+producto1.Precio);
        Console.WriteLine();
        //valores incorreto
        producto1.Nombre = "";
        producto1.Precio = -10;
        // mostrar de nuevo la info
        Console.WriteLine();
        Console.WriteLine("Nombre:"+ producto1.Nombre);
        Console.WriteLine("Precio:"+producto1.Precio);
    }
    }
}