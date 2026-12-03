using Microsoft.Data.Sqlite;

namespace Reservas.Api;

public class ReservasRepository
{
    private readonly string _connectionString = "Data Source=salas.db";

    // Semáforo asíncrono: garantiza que solo 1 hilo modifique/compruebe reservas a la vez
    private static readonly SemaphoreSlim _semaforo = new(1, 1);

    public ReservasRepository()
    {
        InicializarBaseDeDatos();
    }

    private void InicializarBaseDeDatos()
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();

        var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            CREATE TABLE IF NOT EXISTS Salas (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Nombre TEXT NOT NULL,
                Capacidad INTEGER NOT NULL,
                Equipamiento TEXT NOT NULL
            );

            CREATE TABLE IF NOT EXISTS Reservas (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                SalaId INTEGER NOT NULL,
                Usuario TEXT NOT NULL,
                Fecha TEXT NOT NULL,
                HoraInicio TEXT NOT NULL,
                HoraFin TEXT NOT NULL,
                Motivo TEXT NOT NULL,
                FOREIGN KEY(SalaId) REFERENCES Salas(Id)
            );
        ";
        cmd.ExecuteNonQuery();

        // Asegurar catálogo ordenado: primero 6 Salas de Reuniones y luego 5 Salas de Juntas (numeradas)
        (string Nombre, int Capacidad, string Equipamiento)[] salasBase =
        {
            ("Sala Reuniones 1", 6, "Videoconferencia, TV"),
            ("Sala Reuniones 2", 6, "TV 55\", Pizarra Cristal"),
            ("Sala Reuniones 3", 8, "Videoconferencia HD, Pizarra"),
            ("Sala Reuniones 4", 8, "Proyector, Mesa Modular"),
            ("Sala Reuniones 5", 10, "Pantalla Dual, Sistema Audio"),
            ("Sala Reuniones 6", 10, "Videoconferencia 4K, Pizarra"),
            ("Sala Juntas 1", 10, "Proyector 4K, Pizarra"),
            ("Sala Juntas 2", 12, "Proyector 4K, Audio Sala"),
            ("Sala Juntas 3", 14, "Pantalla LED, Videoconferencia"),
            ("Sala Juntas 4", 16, "Doble Pantalla, Microfonía"),
            ("Sala Juntas 5", 20, "Sistema Conferencias, Pizarra")
        };

        cmd.CommandText = "SELECT COUNT(*) FROM Salas WHERE Nombre = 'Sala Reuniones 1'";
        long tieneNuevoCatalogo = (long)(cmd.ExecuteScalar() ?? 0);
        if (tieneNuevoCatalogo == 0)
        {
            cmd.CommandText = "DELETE FROM Reservas; DELETE FROM Salas; DELETE FROM sqlite_sequence WHERE name IN ('Salas','Reservas');";
            cmd.ExecuteNonQuery();

            foreach (var s in salasBase)
            {
                using var insertSala = conn.CreateCommand();
                insertSala.CommandText = "INSERT INTO Salas (Nombre, Capacidad, Equipamiento) VALUES (@nombre, @capacidad, @equipamiento);";
                insertSala.Parameters.AddWithValue("@nombre", s.Nombre);
                insertSala.Parameters.AddWithValue("@capacidad", s.Capacidad);
                insertSala.Parameters.AddWithValue("@equipamiento", s.Equipamiento);
                insertSala.ExecuteNonQuery();
            }
        }
    }

    public async Task<List<Sala>> ObtenerSalasAsync()
    {
        var lista = new List<Sala>();
        await using var conn = new SqliteConnection(_connectionString);
        await conn.OpenAsync();

        var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT Id, Nombre, Capacidad, Equipamiento FROM Salas ORDER BY Id ASC";

        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            lista.Add(new Sala
            {
                Id = reader.GetInt32(0),
                Nombre = reader.GetString(1),
                Capacidad = reader.GetInt32(2),
                Equipamiento = reader.GetString(3)
            });
        }
        return lista;
    }

    public async Task<List<Reserva>> ObtenerReservasPorFechaAsync(string fecha)
    {
        var lista = new List<Reserva>();
        await using var conn = new SqliteConnection(_connectionString);
        await conn.OpenAsync();

        var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            SELECT r.Id, r.SalaId, s.Nombre, r.Usuario, r.Fecha, r.HoraInicio, r.HoraFin, r.Motivo
            FROM Reservas r
            INNER JOIN Salas s ON r.SalaId = s.Id
            WHERE r.Fecha = @fecha
            ORDER BY r.HoraInicio ASC";
        cmd.Parameters.AddWithValue("@fecha", fecha);

        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            lista.Add(new Reserva
            {
                Id = reader.GetInt32(0),
                SalaId = reader.GetInt32(1),
                NombreSala = reader.GetString(2),
                Usuario = reader.GetString(3),
                Fecha = reader.GetString(4),
                HoraInicio = reader.GetString(5),
                HoraFin = reader.GetString(6),
                Motivo = reader.GetString(7)
            });
        }
        return lista;
    }

    // SECCIÓN CRÍTICA PROTEGIDA CON SEMAPHORESLIM
    public async Task<(bool Exito, bool NoEncontrada, string Mensaje, Reserva? Datos)> CrearReservaAsync(Reserva nueva)
    {
        await _semaforo.WaitAsync(); // Entrada a sección crítica
        try
        {
            // Simulamos un pequeño retardo de I/O para evidenciar colisiones en pruebas concurrentes
            await Task.Delay(150);

            await using var conn = new SqliteConnection(_connectionString);
            await conn.OpenAsync();

            // Verificar que la sala existe y obtener su nombre
            var salaCmd = conn.CreateCommand();
            salaCmd.CommandText = "SELECT Nombre FROM Salas WHERE Id = @salaId";
            salaCmd.Parameters.AddWithValue("@salaId", nueva.SalaId);
            var nombreSala = await salaCmd.ExecuteScalarAsync() as string;
            if (nombreSala is null)
            {
                return (false, true, $"No existe ninguna sala con Id {nueva.SalaId}.", null);
            }

            // Comprobar solapamiento horario: (InicioA < FinB) AND (FinA > InicioB)
            var checkCmd = conn.CreateCommand();
            checkCmd.CommandText = @"
                SELECT COUNT(*) FROM Reservas
                WHERE SalaId = @salaId 
                  AND Fecha = @fecha
                  AND (@inicio < HoraFin AND @fin > HoraInicio)";
            checkCmd.Parameters.AddWithValue("@salaId", nueva.SalaId);
            checkCmd.Parameters.AddWithValue("@fecha", nueva.Fecha);
            checkCmd.Parameters.AddWithValue("@inicio", nueva.HoraInicio);
            checkCmd.Parameters.AddWithValue("@fin", nueva.HoraFin);

            long solapamientos = (long)(await checkCmd.ExecuteScalarAsync() ?? 0);
            if (solapamientos > 0)
            {
                return (false, false, "Conflicto de concurrencia: La sala ya está reservada en esa franja horaria.", null);
            }

            nueva.Usuario = (nueva.Usuario ?? string.Empty).Trim();
            nueva.Motivo = (nueva.Motivo ?? string.Empty).Trim();

            // Comprobar que el mismo DNI/usuario no tenga otra sala reservada en esa fecha y franja horaria
            if (!string.IsNullOrEmpty(nueva.Usuario))
            {
                var userCmd = conn.CreateCommand();
                userCmd.CommandText = @"
                    SELECT COUNT(*) FROM Reservas
                    WHERE UPPER(TRIM(Usuario)) = UPPER(@usuario)
                      AND Fecha = @fecha
                      AND (@inicio < HoraFin AND @fin > HoraInicio)";
                userCmd.Parameters.AddWithValue("@usuario", nueva.Usuario);
                userCmd.Parameters.AddWithValue("@fecha", nueva.Fecha);
                userCmd.Parameters.AddWithValue("@inicio", nueva.HoraInicio);
                userCmd.Parameters.AddWithValue("@fin", nueva.HoraFin);

                long solapamientosUsuario = (long)(await userCmd.ExecuteScalarAsync() ?? 0);
                if (solapamientosUsuario > 0)
                {
                    return (false, false, $"Conflicto de usuario: El DNI '{nueva.Usuario}' ya tiene otra sala reservada en esa franja horaria.", null);
                }
            }

            var insertCmd = conn.CreateCommand();
            insertCmd.CommandText = @"
                INSERT INTO Reservas (SalaId, Usuario, Fecha, HoraInicio, HoraFin, Motivo)
                VALUES (@salaId, @usuario, @fecha, @inicio, @fin, @motivo);
                SELECT last_insert_rowid();";
            insertCmd.Parameters.AddWithValue("@salaId", nueva.SalaId);
            insertCmd.Parameters.AddWithValue("@usuario", nueva.Usuario);
            insertCmd.Parameters.AddWithValue("@fecha", nueva.Fecha);
            insertCmd.Parameters.AddWithValue("@inicio", nueva.HoraInicio);
            insertCmd.Parameters.AddWithValue("@fin", nueva.HoraFin);
            insertCmd.Parameters.AddWithValue("@motivo", nueva.Motivo);

            nueva.Id = Convert.ToInt32(await insertCmd.ExecuteScalarAsync());
            nueva.NombreSala = nombreSala;
            return (true, false, "Reserva creada correctamente.", nueva);
        }
        finally
        {
            _semaforo.Release(); // Liberación garantizada del recurso compartido
        }
    }

    public async Task<(bool Encontrada, bool Autorizada, string? Propietario)> EliminarReservaAsync(int id, string? usuario = null)
    {
        await _semaforo.WaitAsync();
        try
        {
            await using var conn = new SqliteConnection(_connectionString);
            await conn.OpenAsync();

            var ownerCmd = conn.CreateCommand();
            ownerCmd.CommandText = "SELECT Usuario FROM Reservas WHERE Id = @id";
            ownerCmd.Parameters.AddWithValue("@id", id);
            var propietario = await ownerCmd.ExecuteScalarAsync() as string;

            if (propietario is null)
                return (false, true, null);

            if (!string.IsNullOrWhiteSpace(usuario) &&
                !string.Equals(propietario.Trim(), usuario.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                return (true, false, propietario);
            }

            var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Reservas WHERE Id = @id";
            cmd.Parameters.AddWithValue("@id", id);

            int filas = await cmd.ExecuteNonQueryAsync();
            return (filas > 0, true, propietario);
        }
        finally
        {
            _semaforo.Release();
        }
    }
}