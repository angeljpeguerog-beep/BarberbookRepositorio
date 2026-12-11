namespace BarberBook.Domain;

public class Reserva
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public int BarberoId { get; set; }
    public int ServicioId { get; set; }
    public DateTime FechaHora { get; set; }
    public string Estado { get; set; } = "Confirmada";

    public Reserva() { }   // constructor vacío

    public Reserva(int clienteId, int barberoId, int servicioId, DateTime fechaHora)
    {
        ClienteId = clienteId;
        BarberoId = barberoId;
        ServicioId = servicioId;
        FechaHora = fechaHora;
    }
}

// Para mostrar reservas con nombres en vez de IDs
public class ReservaDetalle
{
    public int Id { get; set; }
    public string Cliente { get; set; } = "";
    public string Barbero { get; set; } = "";
    public string Servicio { get; set; } = "";
    public DateTime FechaHora { get; set; }
    public string Estado { get; set; } = "";
    public decimal Precio { get; set; }
}