using Reservas.Api;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<ReservasRepository>(); // Instancia única compartida del repositorio

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// ENDPOINTS SOA / REST

app.MapGet("/api/salas", async (ReservasRepository repo) =>
{
    var salas = await repo.ObtenerSalasAsync();
    return Results.Ok(salas);
});

app.MapGet("/api/reservas", async (string fecha, ReservasRepository repo) =>
{
    var reservas = await repo.ObtenerReservasPorFechaAsync(fecha);
    return Results.Ok(reservas);
});

app.MapPost("/api/reservas", async (Reserva nuevaReserva, ReservasRepository repo) =>
{
    if (string.Compare(nuevaReserva.HoraInicio, nuevaReserva.HoraFin) >= 0)
        return Results.BadRequest("La hora de inicio debe ser anterior a la hora de fin.");

    var resultado = await repo.CrearReservaAsync(nuevaReserva);

    if (!resultado.Exito)
        return Results.Conflict(new { mensaje = resultado.Mensaje }); // Código HTTP 409

    return Results.Created($"/api/reservas/{resultado.Datos!.Id}", resultado.Datos); // Código HTTP 201
});

app.MapDelete("/api/reservas/{id:int}", async (int id, ReservasRepository repo) =>
{
    bool eliminada = await repo.EliminarReservaAsync(id);
    return eliminada ? Results.NoContent() : Results.NotFound();
});

app.Run("http://localhost:5000"); // Puerto fijo para conectar fácilmente desde WinForms