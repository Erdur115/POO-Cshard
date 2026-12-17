using System;
namespace ejemplo6._5
{
    class Program
    {
        static void Main(string[] args)
        {
            Persona persona1 = new Persona (Nombre = "Ana", Edad = 35);
            Estudiante estudiante1 = new Estudiante            {
                Nombre = "Carlos", Edad = 20, Carrera = "Computadora"
            };
              Profesor profesor1 = new Profesor
            {
                Nombre = "Maria", Edad = 42, Especialidad = "Programacion"
            };
            // estudiante1.Name = "Carlos";
            // estudiante1.Edad = 20;
            // estudiante1.Carrera = "ciencias de Computadora";


                estudiante1.MostrarInformacion();
            estudiante1.MostrarCarrera();
            profesor1.MostrarEspecialidad();
            persona1.MostrarInformacion();
            profesor1.MostrarInformacion();

            Console.ReadLine();
        }
    }
}

