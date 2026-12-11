using BarberBook.Domain;
using Microsoft.Data.SqlClient;

namespace BarberBook.Data;

public class ServicioRepository
{
    private readonly Conexion _conexion;
    private static List<Servicio>? _cache;   // los servicios casi nunca cambian

    public ServicioRepository(Conexion conexion) => _conexion = conexion;

    public List<Servicio> Listar()
    {
        if (_cache != null) return _cache;   // no vuelve a consultar la BD

        var lista = new List<Servicio>();
        using var cn = _conexion.Crear();
        using var cmd = new SqlCommand(
            "SELECT Id, Nombre, DuracionMin, PrecioBase, Tipo FROM Servicios", cn);
        cn.Open();
        using var rd = cmd.ExecuteReader();
        while (rd.Read())
            lista.Add(ServicioFactory.Crear(
                rd.GetInt32(0), rd.GetString(1), rd.GetInt32(2), rd.GetDecimal(3), rd.GetString(4)));

        _cache = lista;
        return lista;
    }

    public Servicio? ObtenerPorId(int id) => Listar().FirstOrDefault(s => s.Id == id);
}