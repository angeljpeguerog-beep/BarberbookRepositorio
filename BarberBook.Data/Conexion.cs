using Microsoft.Data.SqlClient;

namespace BarberBook.Data;

public class Conexion
{
    private readonly string _cadena;
    public Conexion(string cadena) => _cadena = cadena;

    public SqlConnection Crear() => new SqlConnection(_cadena);
}