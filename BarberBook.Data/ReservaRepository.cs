using BarberBook.Domain;
using Microsoft.Data.SqlClient;

namespace BarberBook.Data;

public class ReservaRepository
{
    private readonly Conexion _conexion;
    public ReservaRepository(Conexion conexion) => _conexion = conexion;

    public int Guardar(Reserva r)
    {
        using var cn = _conexion.Crear();
        using var cmd = new SqlCommand(
            @"INSERT INTO Reservas (ClienteId, BarberoId, ServicioId, FechaHora, Estado)
              OUTPUT INSERTED.Id VALUES (@c, @b, @s, @f, @e)", cn);
        cmd.Parameters.AddWithValue("@c", r.ClienteId);
        cmd.Parameters.AddWithValue("@b", r.BarberoId);
        cmd.Parameters.AddWithValue("@s", r.ServicioId);
        cmd.Parameters.AddWithValue("@f", r.FechaHora);
        cmd.Parameters.AddWithValue("@e", r.Estado);
        try
        {
            cn.Open();
            return (int)cmd.ExecuteScalar()!;
        }
        catch (SqlException ex) when (ex.Number == 547)   // error de llave foránea
        {
            throw new InvalidOperationException("El cliente o el barbero no existe.");
        }
    }

    // ¿El barbero ya tiene una cita que se cruza con este horario?
    public bool HayConflicto(int barberoId, DateTime inicio, DateTime fin)
    {
        using var cn = _conexion.Crear();
        using var cmd = new SqlCommand(
            @"SELECT TOP 1 1
              FROM Reservas r JOIN Servicios s ON s.Id = r.ServicioId
              WHERE r.BarberoId = @b AND r.Estado <> 'Cancelada'
                AND r.FechaHora < @fin
                AND DATEADD(MINUTE, s.DuracionMin, r.FechaHora) > @inicio", cn);
        cmd.Parameters.AddWithValue("@b", barberoId);
        cmd.Parameters.AddWithValue("@inicio", inicio);
        cmd.Parameters.AddWithValue("@fin", fin);
        cn.Open();
        return cmd.ExecuteScalar() != null;
    }

    public List<ReservaDetalle> ListarPorDia(DateTime dia, int? barberoId = null)
    {
        var sql = @"SELECT r.Id, c.Nombre, b.Nombre, s.Nombre, s.DuracionMin, s.PrecioBase, s.Tipo, r.FechaHora, r.Estado
                    FROM Reservas r
                    JOIN Clientes c ON c.Id = r.ClienteId
                    JOIN Barberos b ON b.Id = r.BarberoId
                    JOIN Servicios s ON s.Id = r.ServicioId
                    WHERE r.FechaHora >= @desde AND r.FechaHora < @hasta";
        if (barberoId != null) sql += " AND r.BarberoId = @b";
        sql += " ORDER BY r.FechaHora";

        var lista = new List<ReservaDetalle>();
        using var cn = _conexion.Crear();
        using var cmd = new SqlCommand(sql, cn);
        cmd.Parameters.AddWithValue("@desde", dia.Date);
        cmd.Parameters.AddWithValue("@hasta", dia.Date.AddDays(1));
        if (barberoId != null) cmd.Parameters.AddWithValue("@b", barberoId.Value);
        cn.Open();
        using var rd = cmd.ExecuteReader();
        while (rd.Read())
        {
            var servicio = ServicioFactory.Crear(0, rd.GetString(3), rd.GetInt32(4), rd.GetDecimal(5), rd.GetString(6));
            lista.Add(new ReservaDetalle
            {
                Id = rd.GetInt32(0),
                Cliente = rd.GetString(1),
                Barbero = rd.GetString(2),
                Servicio = servicio.Nombre,
                FechaHora = rd.GetDateTime(7),
                Estado = rd.GetString(8),
                Precio = servicio.CalcularPrecio()   // polimorfismo en acción
            });
        }
        return lista;
    }

    public bool Cancelar(int id)
    {
        using var cn = _conexion.Crear();
        using var cmd = new SqlCommand(
            "UPDATE Reservas SET Estado = 'Cancelada' WHERE Id = @id AND Estado <> 'Cancelada'", cn);
        cmd.Parameters.AddWithValue("@id", id);
        cn.Open();
        return cmd.ExecuteNonQuery() > 0;
    }
}