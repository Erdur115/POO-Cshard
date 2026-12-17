


public class Libro : Material
{
    public string Autor { get; set; }

    // Método para registrar un préstamo con el nombre del lector
    public void RegistrarPrestamo(string lector)
    {
        Console.WriteLine("El lector " + lector + " prestó el libro " + Titulo);
    }

    // Sobrecarga del método con la cantidad de días
    public void RegistrarPrestamo(string lector, int dias)
    {
        Console.WriteLine("El lector " + lector + " prestó el libro " + Titulo + " por " + dias + " días.");
    }
}
