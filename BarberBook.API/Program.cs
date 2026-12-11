using BarberBook.Business;
using BarberBook.Data;

using BarberBook.Business;

var builder = WebApplication.CreateBuilder(args);

var cadena = builder.Configuration.GetConnectionString("BarberBook")!;
builder.Services.AddSingleton(new Conexion(cadena));

builder.Services.AddScoped<ClienteRepository>();
builder.Services.AddScoped<BarberoRepository>();
builder.Services.AddScoped<ServicioRepository>();
builder.Services.AddScoped<ReservaRepository>();
builder.Services.AddScoped<CatalogoService>();
builder.Services.AddScoped<ReservaService>();

builder.Services.AddControllers();

var app = builder.Build();
app.MapControllers();
app.Run();