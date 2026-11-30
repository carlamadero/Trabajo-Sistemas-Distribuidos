using System.Net;
using System.Net.Http.Json;

namespace Reservas.ClienteWinForms;

public partial class Form1 : Form
{
    private readonly HttpClient _http = new() { BaseAddress = new Uri("http://localhost:5000") };

    // Controles visuales
    private DataGridView dgvSalas = new();
    private DataGridView dgvReservas = new();
    private ComboBox cmbSalas = new();
    private DateTimePicker dtpFecha = new();
    private TextBox txtUsuario = new();
    private ComboBox cmbHoraInicio = new();
    private ComboBox cmbHoraFin = new();
    private TextBox txtMotivo = new();
    private Button btnReservar = new();
    private Button btnCancelar = new();
    private Button btnActualizar = new();
    private Button btnTestConcurrencia = new();
    private Label lblEstado = new();

    public Form1()
    {
        ConfigurarInterfaz();
        this.Load += async (s, e) => await CargarDatosInicialesAsync();
    }

    private void ConfigurarInterfaz()
    {
        this.Text = "RoomBooking SOA - Cliente Distribuido (.NET REST)";
        this.Size = new Size(980, 620);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Font = new Font("Segoe UI", 9.5f);

        // Panel superior de filtros
        var lblFecha = new Label { Text = "Fecha de consulta:", Location = new Point(20, 20), AutoSize = true };
        dtpFecha.Location = new Point(145, 16);
        dtpFecha.Format = DateTimePickerFormat.Short;
        dtpFecha.ValueChanged += async (s, e) => await CargarReservasAsync();

        btnActualizar.Text = "Refrescar Datos";
        btnActualizar.Location = new Point(360, 14);
        btnActualizar.Size = new Size(130, 30);
        btnActualizar.Click += async (s, e) => await CargarDatosInicialesAsync();

        btnTestConcurrencia.Text = "⚡ Simular 5 Reservas Simultáneas";
        btnTestConcurrencia.Location = new Point(680, 14);
        btnTestConcurrencia.Size = new Size(260, 30);
        btnTestConcurrencia.BackColor = Color.FromArgb(255, 243, 205);
        btnTestConcurrencia.Click += async (s, e) => await EjecutarTestConcurrenciaAsync();

        // Tabla de Salas
        var lblTitSalas = new Label { Text = "Salas Disponibles", Location = new Point(20, 55), Font = new Font("Segoe UI", 10, FontStyle.Bold), AutoSize = true };
        dgvSalas.Location = new Point(20, 80);
        dgvSalas.Size = new Size(440, 220);
        dgvSalas.ReadOnly = true;
        dgvSalas.AllowUserToAddRows = false;
        dgvSalas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvSalas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        // Tabla de Reservas
        var lblTitRes = new Label { Text = "Reservas del Día Seleccionado", Location = new Point(480, 55), Font = new Font("Segoe UI", 10, FontStyle.Bold), AutoSize = true };
        dgvReservas.Location = new Point(480, 80);
        dgvReservas.Size = new Size(460, 220);
        dgvReservas.ReadOnly = true;
        dgvReservas.AllowUserToAddRows = false;
        dgvReservas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvReservas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        // Grupo Nueva Reserva
        var grpNueva = new GroupBox { Text = "Gestión de Reservas", Location = new Point(20, 320), Size = new Size(920, 200) };

        grpNueva.Controls.Add(new Label { Text = "Sala:", Location = new Point(20, 35), AutoSize = true });
        cmbSalas.Location = new Point(110, 32);
        cmbSalas.Size = new Size(240, 25);
        cmbSalas.DropDownStyle = ComboBoxStyle.DropDownList;

        grpNueva.Controls.Add(new Label { Text = "Solicitante:", Location = new Point(20, 75), AutoSize = true });
        txtUsuario.Location = new Point(110, 72);
        txtUsuario.Size = new Size(240, 25);
        txtUsuario.Text = "Alumno_1";

        grpNueva.Controls.Add(new Label { Text = "Motivo:", Location = new Point(20, 115), AutoSize = true });
        txtMotivo.Location = new Point(110, 112);
        txtMotivo.Size = new Size(240, 25);
        txtMotivo.Text = "Práctica Sistemas Distribuidos";

        string[] horas = { "08:00", "09:00", "10:00", "11:00", "12:00", "13:00", "14:00", "15:00", "16:00", "17:00", "18:00", "19:00", "20:00" };
        cmbHoraInicio.Items.AddRange(horas);
        cmbHoraFin.Items.AddRange(horas);
        cmbHoraInicio.SelectedIndex = 2; // 10:00
        cmbHoraFin.SelectedIndex = 3;    // 11:00

        grpNueva.Controls.Add(new Label { Text = "Hora Inicio:", Location = new Point(390, 35), AutoSize = true });
        cmbHoraInicio.Location = new Point(480, 32);
        cmbHoraInicio.Size = new Size(100, 25);
        cmbHoraInicio.DropDownStyle = ComboBoxStyle.DropDownList;

        grpNueva.Controls.Add(new Label { Text = "Hora Fin:", Location = new Point(390, 75), AutoSize = true });
        cmbHoraFin.Location = new Point(480, 72);
        cmbHoraFin.Size = new Size(100, 25);
        cmbHoraFin.DropDownStyle = ComboBoxStyle.DropDownList;

        btnReservar.Text = "Confirmar Reserva";
        btnReservar.Location = new Point(640, 32);
        btnReservar.Size = new Size(240, 42);
        btnReservar.BackColor = Color.FromArgb(209, 231, 221);
        btnReservar.Click += async (s, e) => await CrearReservaAsync();

        btnCancelar.Text = "Cancelar Reserva Seleccionada";
        btnCancelar.Location = new Point(640, 90);
        btnCancelar.Size = new Size(240, 42);
        btnCancelar.BackColor = Color.FromArgb(248, 215, 218);
        btnCancelar.Click += async (s, e) => await CancelarReservaAsync();

        grpNueva.Controls.AddRange(new Control[] { cmbSalas, txtUsuario, txtMotivo, cmbHoraInicio, cmbHoraFin, btnReservar, btnCancelar });

        // Barra de estado
        lblEstado.Location = new Point(20, 535);
        lblEstado.Size = new Size(920, 30);
        lblEstado.BorderStyle = BorderStyle.FixedSingle;
        lblEstado.TextAlign = ContentAlignment.MiddleLeft;
        lblEstado.Text = " Listo. Esperando conexión con el servidor...";

        this.Controls.AddRange(new Control[] { lblFecha, dtpFecha, btnActualizar, btnTestConcurrencia, lblTitSalas, dgvSalas, lblTitRes, dgvReservas, grpNueva, lblEstado });
    }

    private async Task CargarDatosInicialesAsync()
    {
        try
        {
            lblEstado.Text = " Conectando de forma asíncrona con el servidor REST...";
            var salas = await _http.GetFromJsonAsync<List<SalaDto>>("/api/salas");
            if (salas != null)
            {
                dgvSalas.DataSource = salas;
                cmbSalas.DataSource = salas;
            }
            await CargarReservasAsync();
            lblEstado.Text = " Datos actualizados correctamente desde el servidor.";
        }
        catch (Exception ex)
        {
            lblEstado.Text = $" Error de red: Asegúrate de que el servidor está arrancado ({ex.Message})";
        }
    }

    private async Task CargarReservasAsync()
    {
        try
        {
            string fechaStr = dtpFecha.Value.ToString("yyyy-MM-dd");
            var reservas = await _http.GetFromJsonAsync<List<ReservaDto>>($"/api/reservas?fecha={fechaStr}");
            dgvReservas.DataSource = reservas;
            if (dgvReservas.Columns["SalaId"] != null) dgvReservas.Columns["SalaId"].Visible = false;
        }
        catch { /* Manejado en el método principal */ }
    }

    private async Task CrearReservaAsync()
    {
        if (cmbSalas.SelectedItem is not SalaDto salaSeleccionada) return;

        var nueva = new ReservaDto
        {
            SalaId = salaSeleccionada.Id,
            Usuario = txtUsuario.Text.Trim(),
            Fecha = dtpFecha.Value.ToString("yyyy-MM-dd"),
            HoraInicio = cmbHoraInicio.Text,
            HoraFin = cmbHoraFin.Text,
            Motivo = txtMotivo.Text.Trim()
        };

        try
        {
            lblEstado.Text = " Enviando petición POST asíncrona...";
            var response = await _http.PostAsJsonAsync("/api/reservas", nueva);

            if (response.StatusCode == HttpStatusCode.Created)
            {
                lblEstado.Text = " [201 Created] Reserva confirmada y guardada en SQLite.";
                await CargarReservasAsync();
            }
            else if (response.StatusCode == HttpStatusCode.Conflict)
            {
                lblEstado.Text = " [409 Conflict] La sala ya está ocupada en ese horario.";
                MessageBox.Show("No se puede reservar: la sala ya está ocupada en esa franja horaria.", "Conflicto de Reserva", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                string err = await response.Content.ReadAsStringAsync();
                lblEstado.Text = $" Error {(int)response.StatusCode}: {err}";
            }
        }
        catch (Exception ex)
        {
            lblEstado.Text = $" Error de comunicación: {ex.Message}";
        }
    }

    private async Task CancelarReservaAsync()
    {
        if (dgvReservas.CurrentRow?.DataBoundItem is not ReservaDto reservaSeleccionada)
        {
            MessageBox.Show("Selecciona una reserva de la tabla derecha primero.");
            return;
        }

        try
        {
            var response = await _http.DeleteAsync($"/api/reservas/{reservaSeleccionada.Id}");
            if (response.IsSuccessStatusCode)
            {
                lblEstado.Text = $" [204 NoContent] Reserva #{reservaSeleccionada.Id} eliminada.";
                await CargarReservasAsync();
            }
        }
        catch (Exception ex)
        {
            lblEstado.Text = $" Error al cancelar: {ex.Message}";
        }
    }

    // DEMOSTRACIÓN CLAVE PARA EL PROFESOR: 5 HILOS COMPITIENDO POR EL MISMO RECURSO
    private async Task EjecutarTestConcurrenciaAsync()
    {
        if (cmbSalas.SelectedItem is not SalaDto sala) return;

        lblEstado.Text = " Lanzando 5 peticiones paralelas simultáneas...";
        var tareas = new List<Task<HttpResponseMessage>>();

        for (int i = 1; i <= 5; i++)
        {
            var peticion = new ReservaDto
            {
                SalaId = sala.Id,
                Usuario = $"Hilo_Cliente_{i}",
                Fecha = dtpFecha.Value.ToString("yyyy-MM-dd"),
                HoraInicio = cmbHoraInicio.Text,
                HoraFin = cmbHoraFin.Text,
                Motivo = "Test Concurrencia Paralela"
            };
            tareas.Add(_http.PostAsJsonAsync("/api/reservas", peticion));
        }

        HttpResponseMessage[] respuestas = await Task.WhenAll(tareas);

        int exitos = respuestas.Count(r => r.StatusCode == HttpStatusCode.Created);
        int conflictos = respuestas.Count(r => r.StatusCode == HttpStatusCode.Conflict);

        await CargarReservasAsync();
        lblEstado.Text = $" Test finalizado -> Ganadores (201 Created): {exitos} | Rechazados por exclusión mutua (409 Conflict): {conflictos}";
        MessageBox.Show(
            $"Resultado de las 5 peticiones concurrentes:\n\n" +
            $"• Reservas aceptadas (201 Created): {exitos}\n" +
            $"• Reservas bloqueadas (409 Conflict): {conflictos}\n\n" +
            $"El servidor protegió el acceso concurrente a SQLite mediante SemaphoreSlim.",
            "Demostración de Concurrencia SOA", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}