using BarberBook.Data;
using BarberBook.Domain;

namespace BarberBook.Business;

public class CatalogoService
{
    private readonly ClienteRepository _clientes;
    private readonly BarberoRepository _barberos;
    private readonly ServicioRepository _servicios;

    public CatalogoService(ClienteRepository c, BarberoRepository b, ServicioRepository s)
    {
        _clientes = c; _barberos = b; _servicios = s;
    }

    public Cliente RegistrarCliente(string nombre, string telefono)
    {
        if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(telefono))
            throw new InvalidOperationException("Nombre y teléfono son obligatorios.");
        var c = new Cliente(nombre.Trim(), telefono.Trim());
        c.Id = _clientes.Guardar(c);
        return c;
    }

    // SOBRECARGA: mismo método, recibe el objeto completo
    public Cliente RegistrarCliente(Cliente c) => RegistrarCliente(c.Nombre, c.Telefono);

    public Barbero RegistrarBarbero(string nombre, string telefono, string especialidad)
    {
        if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(telefono))
            throw new InvalidOperationException("Nombre y teléfono son obligatorios.");
        var b = new Barbero(nombre.Trim(), telefono.Trim(), especialidad.Trim());
        b.Id = _barberos.Guardar(b);
        return b;
    }

    public List<Cliente> ListarClientes() => _clientes.Listar();
    public List<Barbero> ListarBarberos() => _barberos.Listar();
    public List<Servicio> ListarServicios() => _servicios.Listar();
}