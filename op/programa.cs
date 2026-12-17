using System;
using System.Diagnostics;

namespace op
{  
    internal class Programa {


    static void Main(string[] args)
   
    {
      Console.WriteLine("== Registro de Producto ==");
       // crear el primer objeto
       Productos producto1 = new Productos("Teclado",45.50 );

            //Mostrar la informacion de los objetos
            producto1.Precio = -10;
            Console.WriteLine("Nombre: " + producto1.Nombre); 
            Console.WriteLine("Precio: " + producto1.Precio);
    }
 }    
}
