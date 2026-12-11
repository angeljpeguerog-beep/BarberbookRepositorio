using BarberBook.Data;
using BarberBook.Domain;

namespace BarberBook.Business;

public class ReservaService
{
    private static readonly TimeSpan Apertura = new(9, 0, 0);
    private static readonly TimeSpan Cierre = new(18, 0, 0);

    private readonly ReservaRepository _reservas;
    private readonly ServicioRepository _servicios;

    public ReservaService(ReservaRepository reservas, ServicioRepository servicios)
    {
        _reservas = reservas;
        _servicios = servicios;
    }

    // SOBRECARGA 1: reservar con IDs
    public Reserva Reservar(int clienteId, int barberoId, int servicioId, DateTime fecha)
    {
        if (fecha < DateTime.Now)
            throw new InvalidOperationException("La fecha debe ser futura.");

        var servicio = _servicios.ObtenerPorId(servicioId)
            ?? throw new InvalidOperationException("El servicio no existe.");

        var fin = fecha.AddMinutes(servicio.DuracionMin);
        if (fecha.TimeOfDay < Apertura || fin.TimeOfDay > Cierre || fin.Date != fecha.Date)
            throw new InvalidOperationException("La barbería atiende de 9:00 a 18:00.");

        if (_reservas.HayConflicto(barberoId, fecha, fin))
            throw new InvalidOperationException("El barbero ya tiene una cita en ese horario.");

        var reserva = new Reserva(clienteId, barberoId, servicioId, fecha);
        reserva.Id = _reservas.Guardar(reserva);
        return reserva;
    }

    // SOBRECARGA 2: reservar con un objeto Reserva
    public Reserva Reservar(Reserva r) =>
        Reservar(r.ClienteId, r.BarberoId, r.ServicioId, r.FechaHora);

    // SOBRECARGA 1: citas de un día
    public List<ReservaDetalle> Consultar(DateTime dia) => _reservas.ListarPorDia(dia);

    // SOBRECARGA 2: citas de un día para un barbero
    public List<ReservaDetalle> Consultar(DateTime dia, int barberoId) =>
        _reservas.ListarPorDia(dia, barberoId);

    public bool Cancelar(int id) => _reservas.Cancelar(id);
}