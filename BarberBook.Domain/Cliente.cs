namespace BarberBook.Domain;

public class Cliente : Persona
{
    public Cliente(string nombre, string telefono) : base(nombre, telefono) { }

    public override string ObtenerResumen() => $"Cliente: {Nombre} - Tel: {Telefono}";
}