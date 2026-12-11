using System.Net.Http.Json;

namespace BarberBook.WinForms;

public class ApiClient
{
    private readonly HttpClient _http;

    public ApiClient(string urlBase) => _http = new HttpClient { BaseAddress = new Uri(urlBase) };

    // ---------- Consultas ----------
    public async Task<List<PersonaDto>> ListarClientes() =>
        await _http.GetFromJsonAsync<List<PersonaDto>>("api/catalogo/clientes") ?? new();

    public async Task<List<BarberoDto>> ListarBarberos() =>
        await _http.GetFromJsonAsync<List<BarberoDto>>("api/catalogo/barberos") ?? new();

    public async Task<List<ServicioDto>> ListarServicios() =>
        await _http.GetFromJsonAsync<List<ServicioDto>>("api/catalogo/servicios") ?? new();

    public async Task<List<ReservaDto>> ListarReservas(DateTime dia, int? barberoId = null)
    {
        var url = $"api/reservas?fecha={dia:yyyy-MM-dd}";
        if (barberoId != null) url += $"&barberoId={barberoId}";
        return await _http.GetFromJsonAsync<List<ReservaDto>>(url) ?? new();
    }

    // ---------- Acciones ----------
    public async Task<Resultado> RegistrarCliente(string nombre, string telefono) =>
        await Leer(await _http.PostAsJsonAsync("api/catalogo/clientes", new { nombre, telefono }),
                   "Cliente registrado correctamente.");

    public async Task<Resultado> RegistrarBarbero(string nombre, string telefono, string especialidad) =>
        await Leer(await _http.PostAsJsonAsync("api/catalogo/barberos", new { nombre, telefono, especialidad }),
                   "Barbero registrado correctamente.");

    public async Task<Resultado> CrearReserva(int clienteId, int barberoId, int servicioId, DateTime fechaHora) =>
        await Leer(await _http.PostAsJsonAsync("api/reservas", new { clienteId, barberoId, servicioId, fechaHora }),
                   "Reserva creada con éxito.");

    public async Task<Resultado> CancelarReserva(int id) =>
        await Leer(await _http.PutAsync($"api/reservas/{id}/cancelar", null),
                   "Reserva cancelada.");

    // Convierte la respuesta HTTP en un resultado simple (ok / mensaje)
    private static async Task<Resultado> Leer(HttpResponseMessage resp, string mensajeOk) =>
        resp.IsSuccessStatusCode
            ? new Resultado(true, mensajeOk)
            : new Resultado(false, await resp.Content.ReadAsStringAsync());
}