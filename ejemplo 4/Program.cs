using System;
namespace ejemplo4{

    internal class Program{

    
    

    static void Main(string[] args)
    {
       //contructor
        Estudiante estudiante1 = new Estudiante("ana", 85);
        //mostrar info
        Console.WriteLine("nombre:"+ estudiante1.Nombre);
        Console.WriteLine("Calificaion:"+estudiante1.Calificacion);
        Console.WriteLine();
        //valores incorreto
        estudiante1.Nombre = "";
        estudiante1.Calificacion = 120;
        // mostrar de nuevo la info
        Console.WriteLine();
        Console.WriteLine("Nombre:"+ estudiante1.Nombre);
        Console.WriteLine("Calificacion:"+estudiante1.Calificacion);
    }
    }
}
