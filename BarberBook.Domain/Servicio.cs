namespace BarberBook.Domain;

public abstract class Servicio
{
    public int Id { get; set; }
    public string Nombre { get; set; }
    public int DuracionMin { get; set; }
    public decimal PrecioBase { get; set; }
    public decimal Precio => CalcularPrecio();   // se envía en el JSON

    protected Servicio(string nombre, int duracionMin, decimal precioBase)
    {
        Nombre = nombre;
        DuracionMin = duracionMin;
        PrecioBase = precioBase;
    }

    public abstract decimal CalcularPrecio();
}

public class Corte : Servicio
{
    public Corte(string nombre, int dur, decimal precio) : base(nombre, dur, precio) { }
    public override decimal CalcularPrecio() => PrecioBase;
}

public class Barba : Servicio
{
    public Barba(string nombre, int dur, decimal precio) : base(nombre, dur, precio) { }
    public override decimal CalcularPrecio() => PrecioBase;
}

public class Combo : Servicio
{
    public Combo(string nombre, int dur, decimal precio) : base(nombre, dur, precio) { }
    public override decimal CalcularPrecio() => PrecioBase * 0.90m;   // 10% de descuento
}

// Crea el tipo correcto según lo que dice la base de datos
public static class ServicioFactory
{
    public static Servicio Crear(int id, string nombre, int dur, decimal precio, string tipo)
    {
        Servicio s = tipo switch
        {
            "Corte" => new Corte(nombre, dur, precio),
            "Barba" => new Barba(nombre, dur, precio),
            _ => new Combo(nombre, dur, precio)
        };
        s.Id = id;
        return s;
    }
}
