using System.Drawing.Drawing2D;
using System.Net;
using System.Net.Http.Json;
using System.Text.RegularExpressions;

namespace Reservas.ClienteWinForms;

public partial class Form1 : Form
{
    private readonly HttpClient _http = new() { BaseAddress = new Uri("http://localhost:5000") };
    private int _tabActiva;
    private bool _sincronizandoSala;
    private DateTime _lunesSemana = CalendarioSemanalControl.ObtenerLunes(DateTime.Today);
    private List<SalaDto> _salasCargadas = new();

    public Form1()
    {
        InitializeComponent();

        string[] horas = { "08:00", "09:00", "10:00", "11:00", "12:00", "13:00", "14:00", "15:00", "16:00", "17:00", "18:00", "19:00", "20:00" };
        cmbHoraInicio.Items.AddRange(horas);
        cmbHoraFin.Items.AddRange(horas);
        cmbHoraInicio.SelectedIndex = 2;
        cmbHoraFin.SelectedIndex = 3;

        AplicarEstiloModerno();
    }

    private void AplicarEstiloModerno()
    {
        UiStyler.AplicarGradienteHeader(pnlHeader, Color.FromArgb(15, 23, 42), Color.FromArgb(30, 41, 59));

        Color fondoHeaderDerecho = Color.FromArgb(29, 40, 58);
        UiStyler.AplicarBotonRedondeado(btnActualizar, Color.FromArgb(51, 65, 85), Color.FromArgb(71, 85, 105), Color.White, 8, fondoHeaderDerecho);
        UiStyler.AplicarBotonRedondeado(btnHoy, Color.FromArgb(226, 232, 240), Color.FromArgb(203, 213, 225), Color.FromArgb(30, 41, 59), 6, Color.FromArgb(241, 245, 249));
        UiStyler.AplicarBotonRedondeado(btnSemanaAnt, Color.FromArgb(226, 232, 240), Color.FromArgb(203, 213, 225), Color.FromArgb(30, 41, 59), 6, Color.FromArgb(241, 245, 249));
        UiStyler.AplicarBotonRedondeado(btnSemanaHoy, Color.FromArgb(37, 99, 235), Color.FromArgb(29, 78, 216), Color.White, 6, Color.FromArgb(241, 245, 249));
        UiStyler.AplicarBotonRedondeado(btnSemanaSig, Color.FromArgb(226, 232, 240), Color.FromArgb(203, 213, 225), Color.FromArgb(30, 41, 59), 6, Color.FromArgb(241, 245, 249));
        UiStyler.AplicarBotonRedondeado(btnReservar, Color.FromArgb(37, 99, 235), Color.FromArgb(29, 78, 216), Color.White, 8, Color.White);
        UiStyler.AplicarBotonRedondeado(btnCancelar, Color.FromArgb(220, 38, 38), Color.FromArgb(185, 28, 28), Color.White, 8, Color.White);

        Color borde = Color.FromArgb(226, 232, 240);
        foreach (var card in new[] { cardSalas, cardReservas, cardGestion, cardCalendario })
            UiStyler.AplicarTarjeta(card, Color.White, borde, 12);
        foreach (var kpi in _kpiReservasCards)
            UiStyler.AplicarTarjeta(kpi, Color.White, borde, 10);

        UiStyler.AplicarEstiloTabla(dgvSalas);
        UiStyler.AplicarEstiloTabla(dgvReservas);

        ConfigurarPillBadge(lblConexionBadge, Color.FromArgb(30, 41, 59));
        ConfigurarPillBadge(lblContadorReservas, Color.White);

        pnlNav.Paint += (_, e) => { using var pen = new Pen(borde, 1f); e.Graphics.DrawLine(pen, 0, pnlNav.Height - 1, pnlNav.Width, pnlNav.Height - 1); };
        pnlEstado.Paint += (_, e) => { using var pen = new Pen(borde, 1f); e.Graphics.DrawLine(pen, 0, 0, pnlEstado.Width, 0); };

        btnTabReservas.Paint += (_, e) => DibujarIndicadorTab(e.Graphics, btnTabReservas, _tabActiva == 0);
        btnTabCalendario.Paint += (_, e) => DibujarIndicadorTab(e.Graphics, btnTabCalendario, _tabActiva == 1);

        CambiarPestana(0);
    }

    private static void ConfigurarPillBadge(Label badge, Color fondoExterior)
    {
        badge.Paint += (_, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.Clear(fondoExterior);
            var rect = new Rectangle(0, 0, badge.Width - 1, badge.Height - 1);
            using var path = UiStyler.CrearRutaRedondeada(rect, rect.Height / 2);
            using var brush = new SolidBrush(badge.BackColor);
            e.Graphics.FillPath(brush, path);
            TextRenderer.DrawText(e.Graphics, badge.Text, badge.Font, badge.ClientRectangle, badge.ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        };
    }

    private static void DibujarIndicadorTab(Graphics g, Button btn, bool activo)
    {
        if (!activo) return;
        using var brush = new SolidBrush(Color.FromArgb(37, 99, 235));
        g.FillRectangle(brush, 12, btn.Height - 3, btn.Width - 24, 3);
    }

    private void CambiarPestana(int indice)
    {
        _tabActiva = indice;
        pnlVistaReservas.Visible = indice == 0;
        pnlVistaCalendario.Visible = indice == 1;

        Button[] tabs = { btnTabReservas, btnTabCalendario };
        for (int i = 0; i < tabs.Length; i++)
        {
            bool act = i == indice;
            tabs[i].ForeColor = act ? Color.FromArgb(37, 99, 235) : Color.FromArgb(100, 116, 139);
            tabs[i].Font = new Font("Segoe UI", 9.5f, act ? FontStyle.Bold : FontStyle.Regular);
            tabs[i].Invalidate();
        }
    }

    private async void Form1_Load(object? sender, EventArgs e) => await CargarDatosInicialesAsync();
    private void btnTabReservas_Click(object? sender, EventArgs e) => CambiarPestana(0);

    private async void btnTabCalendario_Click(object? sender, EventArgs e)
    {
        CambiarPestana(1);
        await CargarCalendarioSemanalAsync();
    }

    private async void btnActualizar_Click(object? sender, EventArgs e)
    {
        await CargarDatosInicialesAsync();
        if (_tabActiva == 1) await CargarCalendarioSemanalAsync();
    }

    private async void dtpFechaConsulta_ValueChanged(object? sender, EventArgs e) => await CargarReservasAsync();

    private void btnHoy_Click(object? sender, EventArgs e) => dtpFechaConsulta.Value = DateTime.Today;

    private void HorarioOSala_Changed(object? sender, EventArgs e)
    {
        if (_sincronizandoSala || cmbSalas.SelectedItem is not SalaDto sala || dgvSalas.Rows.Count == 0) return;
        _sincronizandoSala = true;
        try
        {
            foreach (DataGridViewRow row in dgvSalas.Rows)
            {
                if (row.DataBoundItem is SalaDto item && item.Id == sala.Id)
                {
                    row.Selected = true;
                    break;
                }
            }
        }
        finally { _sincronizandoSala = false; }
    }

    private void dgvSalas_SelectionChanged(object? sender, EventArgs e)
    {
        if (_sincronizandoSala || dgvSalas.CurrentRow?.DataBoundItem is not SalaDto sala) return;
        _sincronizandoSala = true;
        try
        {
            for (int i = 0; i < cmbSalas.Items.Count; i++)
            {
                if (cmbSalas.Items[i] is SalaDto item && item.Id == sala.Id)
                {
                    cmbSalas.SelectedIndex = i;
                    break;
                }
            }
        }
        finally { _sincronizandoSala = false; }
    }

    private async void btnReservar_Click(object? sender, EventArgs e) => await CrearReservaAsync();
    private async void btnCancelar_Click(object? sender, EventArgs e) => await CancelarReservaAsync();

    private void ActualizarBadgeConexion(string estado)
    {
        (lblConexionBadge.Text, lblConexionBadge.BackColor, lblConexionBadge.ForeColor) = estado switch
        {
            "ok" => ("●  API Conectada", Color.FromArgb(6, 78, 59), Color.FromArgb(110, 231, 183)),
            "error" => ("●  Sin conexión", Color.FromArgb(127, 29, 29), Color.FromArgb(252, 165, 165)),
            _ => ("●  Conectando...", Color.FromArgb(30, 41, 59), Color.FromArgb(251, 191, 36))
        };
        lblConexionBadge.Invalidate();
    }

    private void ActualizarEstado(string mensaje, string tipo = "info")
    {
        lblEstado.Text = mensaje;
        (pnlEstado.BackColor, lblEstado.ForeColor, pnlEstadoAcento.BackColor) = tipo switch
        {
            "ok" => (Color.FromArgb(240, 253, 244), Color.FromArgb(22, 101, 52), Color.FromArgb(34, 197, 94)),
            "warn" => (Color.FromArgb(255, 251, 235), Color.FromArgb(146, 64, 14), Color.FromArgb(245, 158, 11)),
            "error" => (Color.FromArgb(254, 242, 242), Color.FromArgb(153, 27, 27), Color.FromArgb(239, 68, 68)),
            _ => (Color.White, Color.FromArgb(30, 41, 59), Color.FromArgb(59, 130, 246))
        };
    }

    private async Task CargarDatosInicialesAsync()
    {
        try
        {
            ActualizarBadgeConexion("loading");
            ActualizarEstado("⏳ Conectando con el servidor REST (http://localhost:5000)...");
            var salas = await _http.GetFromJsonAsync<List<SalaDto>>("/api/salas");
            if (salas != null)
            {
                _salasCargadas = salas;
                _sincronizandoSala = true;
                try
                {
                    dgvSalas.DataSource = salas;
                    cmbSalas.DataSource = new List<SalaDto>(salas);
                    if (dgvSalas.Columns["Id"] is { } colId) { colId.Width = 48; colId.FillWeight = 20; }
                    if (dgvSalas.Columns["Capacidad"] is { } colCap) { colCap.Width = 85; colCap.FillWeight = 30; }
                }
                finally { _sincronizandoSala = false; }
                ActualizarLeyendaSalas();
            }
            await CargarReservasAsync();
            ActualizarBadgeConexion("ok");
            ActualizarEstado("✓ Conectado correctamente. Datos sincronizados con SQLite.", "ok");
        }
        catch (Exception ex)
        {
            ActualizarBadgeConexion("error");
            ActualizarEstado($"✕ Error de conexión: Asegúrate de que Reservas.Api está ejecutándose ({ex.Message})", "error");
        }
    }

    private async Task CargarReservasAsync()
    {
        try
        {
            string fechaStr = dtpFechaConsulta.Value.ToString("yyyy-MM-dd");
            var reservas = await _http.GetFromJsonAsync<List<ReservaDto>>($"/api/reservas?fecha={fechaStr}") ?? new();
            dgvReservas.DataSource = reservas;

            lblContadorReservas.Text = reservas.Count == 1 ? "1 reserva" : $"{reservas.Count} reservas";
            lblContadorReservas.Invalidate();

            if (dgvReservas.Columns["SalaId"] is { } colSalaId) colSalaId.Visible = false;
            if (dgvReservas.Columns["Fecha"] is { } colFecha) colFecha.Visible = false;
            if (dgvReservas.Columns["Id"] is { } colId) { colId.Width = 42; colId.FillWeight = 18; }
            if (dgvReservas.Columns["NombreSala"] is { } colSala) colSala.HeaderText = "Sala";
            if (dgvReservas.Columns["Usuario"] is { } colUser) colUser.HeaderText = "DNI / Solicitante";
            if (dgvReservas.Columns["HoraInicio"] is { } colIni) colIni.HeaderText = "Inicio";
            if (dgvReservas.Columns["HoraFin"] is { } colFin) colFin.HeaderText = "Fin";

            ActualizarKpisReservas(reservas);
        }
        catch (Exception ex)
        {
            ActualizarEstado($"✕ Error al consultar reservas: {ex.Message}", "error");
        }
    }

    private void ActualizarKpisReservas(List<ReservaDto> reservas)
    {
        lblKpiSalas.Text = _salasCargadas.Count.ToString();
        lblKpiReservasDia.Text = reservas.Count.ToString();

        double horas = reservas.Sum(r =>
            TimeSpan.TryParse(r.HoraInicio, out var i) && TimeSpan.TryParse(r.HoraFin, out var f) && f > i
                ? (f - i).TotalHours : 0);
        lblKpiHorasDia.Text = $"{horas:0.#} h";

        lblKpiSalaTop.Text = reservas.Count == 0
            ? "Sin reservas"
            : reservas.GroupBy(r => r.NombreSala).OrderByDescending(g => g.Count()).First().Key;
    }

    private bool ValidarFormularioReserva(out SalaDto sala, out string dni)
    {
        dni = txtDni.Text.Trim().ToUpperInvariant();
        if (cmbSalas.SelectedItem is not SalaDto s)
        {
            sala = null!;
            ActualizarEstado("⚠ Validación: el campo Sala* es obligatorio.", "warn");
            return false;
        }
        sala = s;

        if (dtpFechaReserva.Value == DateTime.MinValue)
        {
            ActualizarEstado("⚠ Validación: el campo Fecha* es obligatorio.", "warn");
            return false;
        }

        if (string.IsNullOrWhiteSpace(cmbHoraInicio.Text) || string.IsNullOrWhiteSpace(cmbHoraFin.Text) ||
            string.Compare(cmbHoraInicio.Text, cmbHoraFin.Text, StringComparison.Ordinal) >= 0)
        {
            ActualizarEstado("⚠ Validación: el campo Horario* es obligatorio (Hora Inicio debe ser menor que Hora Fin).", "warn");
            cmbHoraInicio.Focus();
            return false;
        }

        if (string.IsNullOrWhiteSpace(dni))
        {
            ActualizarEstado("⚠ Validación: el campo DNI* es obligatorio.", "warn");
            txtDni.Focus();
            return false;
        }

        if (!Regex.IsMatch(dni, @"^(\d{8}[A-Z]|[XYZ]\d{7}[A-Z])$"))
        {
            ActualizarEstado("⚠ Validación: introduce un DNI/NIE válido (ej: 12345678A o X1234567A).", "warn");
            txtDni.Focus();
            return false;
        }

        return true;
    }

    private async Task CrearReservaAsync()
    {
        if (!ValidarFormularioReserva(out var sala, out var dni)) return;

        var nueva = new ReservaDto
        {
            SalaId = sala.Id,
            Usuario = dni,
            Fecha = dtpFechaReserva.Value.ToString("yyyy-MM-dd"),
            HoraInicio = cmbHoraInicio.Text,
            HoraFin = cmbHoraFin.Text,
            Motivo = txtMotivo.Text.Trim()
        };

        btnReservar.Enabled = false;
        try
        {
            ActualizarEstado("⏳ Enviando petición POST asíncrona...");
            using var response = await _http.PostAsJsonAsync("/api/reservas", nueva);

            if (response.StatusCode == HttpStatusCode.Created)
            {
                ActualizarEstado($"✓ [201 Created] Reserva confirmada para {dni} el {dtpFechaReserva.Value:dd/MM/yyyy}.", "ok");
                if (dtpFechaConsulta.Value.Date != dtpFechaReserva.Value.Date)
                    dtpFechaConsulta.Value = dtpFechaReserva.Value.Date;
                else
                    await CargarReservasAsync();
            }
            else if (response.StatusCode == HttpStatusCode.Conflict)
            {
                var body = await response.Content.ReadFromJsonAsync<Dictionary<string, string>>();
                string detalle = body != null && body.TryGetValue("mensaje", out var msg)
                    ? msg : "La sala ya está reservada en esa franja horaria.";
                ActualizarEstado($"⚠ [409 Conflict] {detalle}", "warn");
                MessageBox.Show(detalle, "Conflicto de Reserva", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                string err = await response.Content.ReadAsStringAsync();
                ActualizarEstado($"✕ Error {(int)response.StatusCode}: {err}", "error");
            }
        }
        catch (Exception ex) { ActualizarEstado($"✕ Error de red: {ex.Message}", "error"); }
        finally { btnReservar.Enabled = true; }
    }

    private async Task CancelarReservaAsync()
    {
        if (dgvReservas.CurrentRow?.DataBoundItem is not ReservaDto reserva)
        {
            ActualizarEstado("⚠ Selecciona primero una reserva en la tabla derecha para cancelarla.", "warn");
            return;
        }

        string solicitante = txtDni.Text.Trim();
        if (string.IsNullOrWhiteSpace(solicitante))
        {
            ActualizarEstado("⚠ Validación: indica tu DNI* para autorizar la cancelación.", "warn");
            txtDni.Focus();
            return;
        }

        if (!string.Equals(reserva.Usuario.Trim(), solicitante, StringComparison.OrdinalIgnoreCase))
        {
            ActualizarEstado($"⚠ No autorizado: la reserva #{reserva.Id} pertenece a '{reserva.Usuario}', no a '{solicitante}'.", "warn");
            MessageBox.Show($"No puedes cancelar la reserva #{reserva.Id} porque pertenece a '{reserva.Usuario}' y el DNI* indicado es '{solicitante}'.",
                "Solicitante distinto", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        btnCancelar.Enabled = false;
        try
        {
            using var response = await _http.DeleteAsync($"/api/reservas/{reserva.Id}?usuario={Uri.EscapeDataString(solicitante)}");
            if (response.IsSuccessStatusCode)
            {
                ActualizarEstado($"✓ [204 NoContent] Reserva #{reserva.Id} eliminada correctamente.", "ok");
                await CargarReservasAsync();
            }
            else if (response.StatusCode == HttpStatusCode.Forbidden)
            {
                ActualizarEstado($"⚠ [403 Forbidden] La reserva #{reserva.Id} pertenece a otro solicitante.", "warn");
                MessageBox.Show($"No se puede cancelar la reserva #{reserva.Id} porque pertenece a otro solicitante.",
                    "Cancelación denegada", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                ActualizarEstado($"✕ Error {(int)response.StatusCode} al cancelar: {await response.Content.ReadAsStringAsync()}", "error");
            }
        }
        catch (Exception ex) { ActualizarEstado($"✕ Error al cancelar: {ex.Message}", "error"); }
        finally { btnCancelar.Enabled = true; }
    }

    private async Task CambiarSemanaAsync(int dias)
    {
        _lunesSemana = _lunesSemana.AddDays(dias);
        await CargarCalendarioSemanalAsync();
    }

    private async Task CargarCalendarioSemanalAsync()
    {
        try
        {
            DateTime viernes = _lunesSemana.AddDays(4);
            lblRangoSemana.Text = $"Semana del {_lunesSemana:dd/MM/yyyy} al {viernes:dd/MM/yyyy}";
            ActualizarEstado($"⏳ Descargando ocupación semanal (5 días en paralelo con Task.WhenAll)...");

            var tareas = Enumerable.Range(0, 5)
                .Select(i => _http.GetFromJsonAsync<List<ReservaDto>>($"/api/reservas?fecha={_lunesSemana.AddDays(i):yyyy-MM-dd}"))
                .ToArray();
            var resultados = await Task.WhenAll(tareas);
            var lista = resultados.Select(r => r ?? new List<ReservaDto>()).ToList();

            calendarioSemanal.CargarSemana(_lunesSemana, lista);
            int total = lista.Sum(d => d.Count);
            ActualizarEstado($"✓ Calendario semanal actualizado: {total} reserva(s) entre lunes y viernes.", "ok");
        }
        catch (Exception ex)
        {
            ActualizarEstado($"✕ Error al cargar calendario semanal: {ex.Message}", "error");
        }
    }

    private void ActualizarLeyendaSalas()
    {
        pnlLeyendaSalas.Controls.Clear();
        foreach (var sala in _salasCargadas)
        {
            var item = new Label
            {
                Text = $"■ {sala.Nombre}",
                AutoSize = true,
                Font = new Font("Segoe UI", 8.25f, FontStyle.Bold),
                ForeColor = CalendarioSemanalControl.ColorParaSala(sala.Id),
                Padding = new Padding(0, 2, 10, 2)
            };
            pnlLeyendaSalas.Controls.Add(item);
        }
    }

    private static void MostrarDetalleReserva(ReservaDto r)
    {
        using var dlg = new Form
        {
            Text = $"Detalle de Reserva #{r.Id}",
            Size = new Size(400, 270),
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false,
            StartPosition = FormStartPosition.CenterParent,
            BackColor = Color.White
        };
        var barra = new Panel { Dock = DockStyle.Top, Height = 6, BackColor = CalendarioSemanalControl.ColorParaSala(r.SalaId) };
        var lbl = new Label
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(18, 14, 18, 10),
            Font = new Font("Segoe UI", 10f),
            ForeColor = Color.FromArgb(15, 23, 42),
            Text = $"Sala: {r.NombreSala}\nFecha: {r.Fecha}\nHorario: {r.HoraInicio} – {r.HoraFin}\nDNI / Solicitante: {r.Usuario}\nMotivo: {(string.IsNullOrWhiteSpace(r.Motivo) ? "Sin especificar" : r.Motivo)}"
        };
        var btnCerrar = new Button { Text = "Cerrar", DialogResult = DialogResult.OK, Dock = DockStyle.Bottom, Height = 38, FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(241, 245, 249), Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };
        btnCerrar.FlatAppearance.BorderSize = 0;
        dlg.Controls.AddRange(new Control[] { lbl, btnCerrar, barra });
        dlg.AcceptButton = btnCerrar;
        dlg.ShowDialog();
    }
}
