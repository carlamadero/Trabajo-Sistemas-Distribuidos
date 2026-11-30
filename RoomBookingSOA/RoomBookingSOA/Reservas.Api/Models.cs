namespace Reservas.Api;

public class Sala
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public int Capacidad { get; set; }
    public string Equipamiento { get; set; } = string.Empty;
}

public class Reserva
{
    public int Id { get; set; }
    public int SalaId { get; set; }
    public string NombreSala { get; set; } = string.Empty;
    public string Usuario { get; set; } = string.Empty;
    public string Fecha { get; set; } = string.Empty;       // Formato YYYY-MM-DD
    public string HoraInicio { get; set; } = string.Empty;  // Formato HH:mm
    public string HoraFin { get; set; } = string.Empty;     // Formato HH:mm
    public string Motivo { get; set; } = string.Empty;
}