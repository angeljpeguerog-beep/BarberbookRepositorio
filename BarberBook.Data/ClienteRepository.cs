using BarberBook.Domain;
using Microsoft.Data.SqlClient;

namespace BarberBook.Data;

public class ClienteRepository
{
    private readonly Conexion _conexion;
    public ClienteRepository(Conexion conexion) => _conexion = conexion;

    public int Guardar(Cliente c)
    {
        using var cn = _conexion.Crear();
        using var cmd = new SqlCommand(
            "INSERT INTO Clientes (Nombre, Telefono) OUTPUT INSERTED.Id VALUES (@n, @t)", cn);
        cmd.Parameters.AddWithValue("@n", c.Nombre);
        cmd.Parameters.AddWithValue("@t", c.Telefono);
        cn.Open();
        return (int)cmd.ExecuteScalar()!;
    }

    public List<Cliente> Listar()
    {
        var lista = new List<Cliente>();
        using var cn = _conexion.Crear();
        using var cmd = new SqlCommand("SELECT Id, Nombre, Telefono FROM Clientes ORDER BY Nombre", cn);
        cn.Open();
        using var rd = cmd.ExecuteReader();
        while (rd.Read())
            lista.Add(new Cliente(rd.GetString(1), rd.GetString(2)) { Id = rd.GetInt32(0) });
        return lista;
    }
}