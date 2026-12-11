using BarberBook.Domain;
using Microsoft.Data.SqlClient;

namespace BarberBook.Data;

public class BarberoRepository
{
    private readonly Conexion _conexion;
    public BarberoRepository(Conexion conexion) => _conexion = conexion;

    public int Guardar(Barbero b)
    {
        using var cn = _conexion.Crear();
        using var cmd = new SqlCommand(
            "INSERT INTO Barberos (Nombre, Telefono, Especialidad) OUTPUT INSERTED.Id VALUES (@n, @t, @e)", cn);
        cmd.Parameters.AddWithValue("@n", b.Nombre);
        cmd.Parameters.AddWithValue("@t", b.Telefono);
        cmd.Parameters.AddWithValue("@e", b.Especialidad);
        cn.Open();
        return (int)cmd.ExecuteScalar()!;
    }

    public List<Barbero> Listar()
    {
        var lista = new List<Barbero>();
        using var cn = _conexion.Crear();
        using var cmd = new SqlCommand("SELECT Id, Nombre, Telefono, Especialidad FROM Barberos ORDER BY Nombre", cn);
        cn.Open();
        using var rd = cmd.ExecuteReader();
        while (rd.Read())
            lista.Add(new Barbero(rd.GetString(1), rd.GetString(2), rd.GetString(3)) { Id = rd.GetInt32(0) });
        return lista;
    }
}