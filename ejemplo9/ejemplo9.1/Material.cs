


public class Material
{
    public string Titulo { get; set; }
    public int Codigo { get; set; }

    // Campo privado para proteger el costo de reposición
    private double costo;

    // Propiedad pública para consultar y modificar el costo
    public double Costo
    {
        get { return costo; }
        set { costo = value; }
    }
}
