
using System;

class Program
{
    static void Main(string[] args)
    {
        // Crear objeto de la clase Libro
        Libro libro = new Libro();

        // Asignar datos de ejemplo
        libro.Titulo = "Don Quijote";
        libro.Codigo = 101;
        libro.Costo = 25.50;
        libro.Autor = "Miguel de Cervantes";

        // Mostrar información del libro
        Console.WriteLine("Titulo: " + libro.Titulo);
        Console.WriteLine("Codigo: " + libro.Codigo);
        Console.WriteLine("Costo: $" + libro.Costo);
        Console.WriteLine("Autor: " + libro.Autor);

        // Llamar los dos métodos sobrecargados
        libro.RegistrarPrestamo("Juan");
        libro.RegistrarPrestamo("Pedro", 7);

        Console.ReadKey();
    }
}

