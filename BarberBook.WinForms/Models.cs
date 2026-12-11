namespace BarberBook.WinForms;

public record PersonaDto(int Id, string Nombre, string Telefono);
public record BarberoDto(int Id, string Nombre, string Telefono, string Especialidad);

public record ServicioDto(int Id, string Nombre, int DuracionMin, decimal PrecioBase, decimal Precio)
{
    public string Texto => $"{Nombre} ({DuracionMin} min) - RD$ {Precio:N2}";
}

public record ReservaDto(int Id, string Cliente, string Barbero, string Servicio,
                         DateTime FechaHora, string Estado, decimal Precio);

public record Resultado(bool Ok, string Mensaje);
