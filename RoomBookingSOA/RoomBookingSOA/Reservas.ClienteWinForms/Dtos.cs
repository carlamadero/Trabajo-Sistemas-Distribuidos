namespace Reservas.ClienteWinForms;

public class SalaDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public int Capacidad { get; set; }
    public string Equipamiento { get; set; } = string.Empty;
    public override string ToString() => $"{Nombre} (Cap: {Capacidad})";
}

public class ReservaDto
{
    public int Id { get; set; }
    public int SalaId { get; set; }
    public string NombreSala { get; set; } = string.Empty;
    public string Usuario { get; set; } = string.Empty;
    public string Fecha { get; set; } = string.Empty;
    public string HoraInicio { get; set; } = string.Empty;
    public string HoraFin { get; set; } = string.Empty;
    public string Motivo { get; set; } = string.Empty;
}