using Reservas.Api;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddSingleton<ReservasRepository>(); // Instancia única compartida del repositorio

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// ENDPOINTS SOA / REST

app.MapGet("/", () => Results.Ok(new
{
    servicio = "RoomBooking SOA API",
    estado = "activo",
    endpoints = new[] { "/api/salas", "/api/reservas?fecha=YYYY-MM-DD", "/openapi/v1.json" }
}));

app.MapGet("/api/salas", async (ReservasRepository repo) =>
{
    var salas = await repo.ObtenerSalasAsync();
    return Results.Ok(salas);
});

app.MapGet("/api/reservas", async (string? fecha, ReservasRepository repo) =>
{
    if (string.IsNullOrWhiteSpace(fecha))
        return Results.BadRequest("El parámetro 'fecha' es obligatorio (YYYY-MM-DD).");

    var reservas = await repo.ObtenerReservasPorFechaAsync(fecha);
    return Results.Ok(reservas);
});

app.MapPost("/api/reservas", async (Reserva nuevaReserva, ReservasRepository repo) =>
{
    if (nuevaReserva.SalaId <= 0 ||
        string.IsNullOrWhiteSpace(nuevaReserva.Fecha) ||
        string.IsNullOrWhiteSpace(nuevaReserva.HoraInicio) ||
        string.IsNullOrWhiteSpace(nuevaReserva.HoraFin))
    {
        return Results.BadRequest("SalaId, Fecha, HoraInicio y HoraFin son obligatorios.");
    }

    if (string.Compare(nuevaReserva.HoraInicio, nuevaReserva.HoraFin, StringComparison.Ordinal) >= 0)
        return Results.BadRequest("La hora de inicio debe ser anterior a la hora de fin.");

    var resultado = await repo.CrearReservaAsync(nuevaReserva);

    if (!resultado.Exito)
        return resultado.NoEncontrada
            ? Results.NotFound(new { mensaje = resultado.Mensaje })
            : Results.Conflict(new { mensaje = resultado.Mensaje }); // Código HTTP 409

    return Results.Created($"/api/reservas/{resultado.Datos!.Id}", resultado.Datos); // Código HTTP 201
});

app.MapDelete("/api/reservas/{id:int}", async (int id, string? usuario, ReservasRepository repo) =>
{
    var resultado = await repo.EliminarReservaAsync(id, usuario);
    if (!resultado.Encontrada)
        return Results.NotFound(new { mensaje = $"No existe ninguna reserva con Id {id}." });

    if (!resultado.Autorizada)
        return Results.Json(
            new { mensaje = $"No puedes cancelar la reserva #{id}: pertenece a '{resultado.Propietario}'." },
            statusCode: StatusCodes.Status403Forbidden);

    return Results.NoContent();
});

app.Run("http://localhost:5000"); // Puerto fijo para conectar fácilmente desde WinForms