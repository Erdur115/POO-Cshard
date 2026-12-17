using System;

namespace ejemplo5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Vehiculo vehiculo1 = new Vehiculo();
            Auto auto1 = new Auto();

            vehiculo1.Marca = "Toyota";

            vehiculo1.Modelo = "Corolla";

            vehiculo1.YearFabrication = 2020;

            Console.WriteLine("Marca:"+vehiculo1.Marca);

            auto1.Marca = "Ford";
            auto1.YearFabrication = 2024;
            auto1.puertas = 4;
            auto1.TipoAuto = "sedan";

            Console.WriteLine();

            Console.WriteLine("Marca:"+auto1.Marca);
            Console.WriteLine("Año de fabricacion:"+auto1.YearFabrication);
            Console.WriteLine("Cantidad de puertas:"+auto1.puertas);
            Console.WriteLine("Tipo de auto:"+auto1.TipoAuto);
            Console.WriteLine();
            // metodos heredados
            auto1.Encender();
            auto1.Acelerar();
            //metodos propios
            auto1.AbrirPuertas();
            auto1.CerrarPuertas();
            // metodo heredado
            auto1.Apagar();
        }
    }
}