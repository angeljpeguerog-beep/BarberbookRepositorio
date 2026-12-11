namespace BarberBook.Domain;

public abstract class Persona
{
    public int Id { get; set; }
    public string Nombre { get; set; }
    public string Telefono { get; set; }

    protected Persona(string nombre, string telefono)
    {
        Nombre = nombre;
        Telefono = telefono;
    }

    public abstract string ObtenerResumen();
}