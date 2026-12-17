using System;
namespace ejemplo
{
    internal class Programa
    {
        static void Main(string[] args)
        {
            Persona persona1 = new Persona("Juan", 30);
            //persona1.Nombre = "Juan";
            persona1.Edad = -40;
          //persona1.Nombre = "ana";
            Console.WriteLine("Nombre: " + persona1.Nombre);
            Console.WriteLine("Edad: " + persona1.Edad);
        }
    }
}