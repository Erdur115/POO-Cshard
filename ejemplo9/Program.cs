
using System;

class Program
{
    static void Main(string[] args)
    {
        // Crear objeto de la clase Supervisor
        Supervisor supervisor = new Supervisor();

        // Asignar datos de ejemplo
        supervisor.Nombre = "Carlos";
        supervisor.NumeroEmpleado = 101;
        supervisor.Salario = 3000;
        supervisor.Departamento = "Recursos Humanos";

        // Mostrar información del supervisor
        supervisor.MostrarInformacion();

        Console.ReadKey();
    }
}

