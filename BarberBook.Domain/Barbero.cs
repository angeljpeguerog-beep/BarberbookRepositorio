namespace BarberBook.Domain;

public class Barbero : Persona
{
    public string Especialidad { get; set; }

    public Barbero(string nombre, string telefono, string especialidad)
        : base(nombre, telefono)
    {
        Especialidad = especialidad;
    }

    public override string ObtenerResumen() => $"Barbero: {Nombre} ({Especialidad})";
}