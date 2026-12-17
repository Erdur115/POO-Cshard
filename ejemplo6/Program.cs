using System;
namespace ejemplo6
{
    public class Program
    {
        static void Main(string[] args)
        {
            // contrutor
            Perro perro1 = new Perro();
            // Valores
            perro1.Nombre = "Max";
            perro1.Edad = 3;
            perro1.Raza = "Labrador";
           // mostrar metodos
            perro1.MostrarInformacion();
            perro1.MostrarRaza();
        }
    }
}
