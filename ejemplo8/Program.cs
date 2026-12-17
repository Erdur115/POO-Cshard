using System;

namespace ejemplo8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Perro rex = new Perro
            {
                Nombre = "Rex",
                Edad = 5,
                Dueno = "Juan",
                Raza = "Labrador"
            };
            Gato felix = new Gato
            {
                Nombre = "Felix",
                Edad = 3,
                Dueno = "Pedro",
                ColorPelaje = "Negro"
            };
            Tortuga tina = new Tortuga
            {
                Nombre = "Tina",
                Edad = 10,
                Dueno = "Pedro",
                TipoCaparazon = "Duro"
            };
            rex.EmitirSonido();
            felix.EmitirSonido();
            tina.EmitirSonido();
            
            rex.MostrarInformacion();
            felix.MostrarInformacion();
            tina.MostrarInformacion();
        }
    }
}