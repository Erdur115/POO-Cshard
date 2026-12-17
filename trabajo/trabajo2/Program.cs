using System;

namespace trabajo2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //crear un contructor
            Gerente gerente1 = new Gerente();

            //asignar valores a los atributos

            gerente1.nombre = "Carlos Rivera";
            gerente1.edad = 35;
            gerente1.departamento = "Tecnologia";

            //mostrar informacion del gerente
            
            gerente1.MostrarInformacion();
        }
    }
}