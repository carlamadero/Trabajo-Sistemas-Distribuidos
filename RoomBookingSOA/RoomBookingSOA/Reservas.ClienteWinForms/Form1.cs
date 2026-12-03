using System.Drawing.Drawing2D;
using System.Net;
using System.Net.Http.Json;

namespace Reservas.ClienteWinForms;

public partial class Form1 : Form
{
    private readonly HttpClient _http = new() { BaseAddress = new Uri("http://localhost:5000") };
    private bool _vistaConcurrenciaActiva;
    private bool _sincronizandoSala;

    public Form1()
    {
        InitializeComponent();

        string[] horas = { "08:00", "09:00", "10:00", "11:00", "12:00", "13:00", "14:00", "15:00", "16:00", "17:00", "18:00", "19:00", "20:00" };
        cmbHoraInicio.Items.AddRange(horas);
        cmbHoraFin.Items.AddRange(horas);
        cmbHoraInicio.SelectedIndex = 2;
        cmbHoraFin.SelectedIndex = 3;

        AplicarEstiloModerno();
        ActualizarObjetivoTest();
    }

    private void AplicarEstiloModerno()
    {
        UiStyler.AplicarGradienteHeader(pnlHeader, Color.FromArgb(15, 23, 42), Color.FromArgb(30, 41, 59));

        Color fondoHeaderDerecho = Color.FromArgb(29, 40, 58);
        UiStyler.AplicarBotonRedondeado(btnActualizar, Color.FromArgb(51, 65, 85), Color.FromArgb(71, 85, 105), Color.White, 8, fondoHeaderDerecho);
        UiStyler.AplicarBotonRedondeado(btnHoy, Color.FromArgb(226, 232, 240), Color.FromArgb(203, 213, 225), Color.FromArgb(30, 41, 59), 6, Color.FromArgb(241, 245, 249));
        UiStyler.AplicarBotonRedondeado(btnReservar, Color.FromArgb(37, 99, 235), Color.FromArgb(29, 78, 216), Color.White, 8, Color.White);
        UiStyler.AplicarBotonRedondeado(btnCancelar, Color.FromArgb(220, 38, 38), Color.FromArgb(185, 28, 28), Color.White, 8, Color.White);
        UiStyler.AplicarBotonRedondeado(btnTestConcurrencia, Color.FromArgb(245, 158, 11), Color.FromArgb(217, 119, 6), Color.FromArgb(15, 23, 42), 8, Color.White);
        UiStyler.AplicarBotonRedondeado(btnLimpiarLog, Color.FromArgb(100, 116, 139), Color.FromArgb(71, 85, 105), Color.White, 8, Color.White);

        Color bordeTarjeta = Color.FromArgb(226, 232, 240);
        UiStyler.AplicarTarjeta(cardSalas, Color.White, bordeTarjeta, 12);
        UiStyler.AplicarTarjeta(cardReservas, Color.White, bordeTarjeta, 12);
        UiStyler.AplicarTarjeta(cardGestion, Color.White, bordeTarjeta, 12);
        UiStyler.AplicarTarjeta(cardConcurrenciaTop, Color.White, bordeTarjeta, 12);
        UiStyler.AplicarTarjeta(cardKpiTotal, Color.White, bordeTarjeta, 10);
        UiStyler.AplicarTarjeta(cardKpiExitos, Color.White, Color.FromArgb(187, 247, 208), 10);
        UiStyler.AplicarTarjeta(cardKpiConflictos, Color.White, Color.FromArgb(253, 230, 138), 10);

        UiStyler.AplicarEstiloTabla(dgvSalas);
        UiStyler.AplicarEstiloTabla(dgvReservas);

        ConfigurarPillBadge(lblConexionBadge, Color.FromArgb(30, 41, 59));
        ConfigurarPillBadge(lblContadorReservas, Color.White);

        pnlNav.Paint += (_, e) =>
        {
            using var pen = new Pen(Color.FromArgb(226, 232, 240), 1f);
            e.Graphics.DrawLine(pen, 0, pnlNav.Height - 1, pnlNav.Width, pnlNav.Height - 1);
        };

        pnlEstado.Paint += (_, e) =>
        {
            using var pen = new Pen(Color.FromArgb(226, 232, 240), 1f);
            e.Graphics.DrawLine(pen, 0, 0, pnlEstado.Width, 0);
        };

        btnTabReservas.Paint += (_, e) => DibujarIndicadorTab(e.Graphics, btnTabReservas, !_vistaConcurrenciaActiva);
        btnTabConcurrencia.Paint += (_, e) => DibujarIndicadorTab(e.Graphics, btnTabConcurrencia, _vistaConcurrenciaActiva);

        CambiarPestana(false);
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

            TextRenderer.DrawText(
                e.Graphics,
                badge.Text,
                badge.Font,
                badge.ClientRectangle,
                badge.ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        };
    }

    private static void DibujarIndicadorTab(Graphics g, Button btn, bool activo)
    {
        if (!activo) return;
        using var brush = new SolidBrush(Color.FromArgb(37, 99, 235));
        g.FillRectangle(brush, 12, btn.Height - 3, btn.Width - 24, 3);
    }

    private void CambiarPestana(bool mostrarConcurrencia)
    {
        _vistaConcurrenciaActiva = mostrarConcurrencia;
        pnlVistaReservas.Visible = !mostrarConcurrencia;
        pnlVistaConcurrencia.Visible = mostrarConcurrencia;

        btnTabReservas.ForeColor = !mostrarConcurrencia ? Color.FromArgb(37, 99, 235) : Color.FromArgb(100, 116, 139);
        btnTabReservas.Font = new Font("Segoe UI", 9.5F, !mostrarConcurrencia ? FontStyle.Bold : FontStyle.Regular);
        btnTabConcurrencia.ForeColor = mostrarConcurrencia ? Color.FromArgb(37, 99, 235) : Color.FromArgb(100, 116, 139);
        btnTabConcurrencia.Font = new Font("Segoe UI", 9.5F, mostrarConcurrencia ? FontStyle.Bold : FontStyle.Regular);

        btnTabReservas.Invalidate();
        btnTabConcurrencia.Invalidate();
        ActualizarObjetivoTest();
    }

    private async void Form1_Load(object sender, EventArgs e)
    {
        await CargarDatosInicialesAsync();
    }

    private void btnTabReservas_Click(object sender, EventArgs e) => CambiarPestana(false);

    private void btnTabConcurrencia_Click(object sender, EventArgs e) => CambiarPestana(true);

    private async void btnActualizar_Click(object sender, EventArgs e)
    {
        await CargarDatosInicialesAsync();
    }

    private async void dtpFecha_ValueChanged(object sender, EventArgs e)
    {
        ActualizarObjetivoTest();
        await CargarReservasAsync();
    }

    private void btnHoy_Click(object sender, EventArgs e)
    {
        dtpFecha.Value = DateTime.Today;
    }

    private void HorarioOSala_Changed(object sender, EventArgs e)
    {
        if (!_sincronizandoSala && cmbSalas.SelectedItem is SalaDto sala && dgvSalas.Rows.Count > 0)
        {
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
            finally
            {
                _sincronizandoSala = false;
            }
        }
        ActualizarObjetivoTest();
    }

    private void dgvSalas_SelectionChanged(object sender, EventArgs e)
    {
        if (_sincronizandoSala) return;
        if (dgvSalas.CurrentRow?.DataBoundItem is not SalaDto sala) return;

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
        finally
        {
            _sincronizandoSala = false;
        }
        ActualizarObjetivoTest();
    }

    private async void btnReservar_Click(object sender, EventArgs e)
    {
        await CrearReservaAsync();
    }

    private async void btnCancelar_Click(object sender, EventArgs e)
    {
        await CancelarReservaAsync();
    }

    private async void btnTestConcurrencia_Click(object sender, EventArgs e)
    {
        await EjecutarTestConcurrenciaAsync();
    }

    private void btnLimpiarLog_Click(object sender, EventArgs e)
    {
        txtLogConcurrencia.Clear();
        lblKpiTotal.Text = "—";
        lblKpiExitos.Text = "—";
        lblKpiConflictos.Text = "—";
    }

    private void ActualizarObjetivoTest()
    {
        string nombreSala = cmbSalas.SelectedItem is SalaDto sala ? sala.Nombre : "Sin sala seleccionada";
        lblObjetivoTest.Text = $"Objetivo actual: {nombreSala}  •  {dtpFecha.Value:dd/MM/yyyy}  •  {cmbHoraInicio.Text} - {cmbHoraFin.Text}";
    }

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
                _sincronizandoSala = true;
                try
                {
                    dgvSalas.DataSource = salas;
                    cmbSalas.DataSource = new List<SalaDto>(salas);
                    if (dgvSalas.Columns["Id"] is { } colId)
                    {
                        colId.Width = 48;
                        colId.FillWeight = 20;
                    }
                    if (dgvSalas.Columns["Capacidad"] is { } colCap)
                    {
                        colCap.Width = 85;
                        colCap.FillWeight = 30;
                    }
                }
                finally
                {
                    _sincronizandoSala = false;
                }
            }
            await CargarReservasAsync();
            ActualizarObjetivoTest();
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
            string fechaStr = dtpFecha.Value.ToString("yyyy-MM-dd");
            var reservas = await _http.GetFromJsonAsync<List<ReservaDto>>($"/api/reservas?fecha={fechaStr}");
            dgvReservas.DataSource = reservas;

            int total = reservas?.Count ?? 0;
            lblContadorReservas.Text = total == 1 ? "1 reserva" : $"{total} reservas";
            lblContadorReservas.Invalidate();

            if (dgvReservas.Columns["SalaId"] is { } colSalaId) colSalaId.Visible = false;
            if (dgvReservas.Columns["Fecha"] is { } colFecha) colFecha.Visible = false;
            if (dgvReservas.Columns["Id"] is { } colId)
            {
                colId.Width = 42;
                colId.FillWeight = 18;
            }
            if (dgvReservas.Columns["NombreSala"] is { } colNombreSala) colNombreSala.HeaderText = "Sala";
            if (dgvReservas.Columns["HoraInicio"] is { } colInicio) colInicio.HeaderText = "Inicio";
            if (dgvReservas.Columns["HoraFin"] is { } colFin) colFin.HeaderText = "Fin";
        }
        catch (Exception ex)
        {
            ActualizarEstado($"✕ Error al consultar reservas: {ex.Message}", "error");
        }
    }

    private async Task CrearReservaAsync()
    {
        if (cmbSalas.SelectedItem is not SalaDto sala)
        {
            ActualizarEstado("⚠ No hay salas cargadas. Inicia Reservas.Api y pulsa 'Actualizar Datos'.", "warn");
            return;
        }

        var nueva = new ReservaDto
        {
            SalaId = sala.Id,
            Usuario = string.IsNullOrWhiteSpace(txtUsuario.Text) ? "Anónimo" : txtUsuario.Text.Trim(),
            Fecha = dtpFecha.Value.ToString("yyyy-MM-dd"),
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
                ActualizarEstado("✓ [201 Created] Reserva confirmada y guardada en la base de datos.", "ok");
                await CargarReservasAsync();
            }
            else if (response.StatusCode == HttpStatusCode.Conflict)
            {
                ActualizarEstado("⚠ [409 Conflict] La sala ya está reservada en esa franja horaria.", "warn");
                MessageBox.Show("No se puede completar la reserva: la sala ya está ocupada en ese horario.",
                    "Conflicto de Reserva", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                string err = await response.Content.ReadAsStringAsync();
                ActualizarEstado($"✕ Error {(int)response.StatusCode}: {err}", "error");
            }
        }
        catch (Exception ex)
        {
            ActualizarEstado($"✕ Error de red: {ex.Message}", "error");
        }
        finally
        {
            btnReservar.Enabled = true;
        }
    }

    private async Task CancelarReservaAsync()
    {
        if (dgvReservas.CurrentRow?.DataBoundItem is not ReservaDto reserva)
        {
            ActualizarEstado("⚠ Selecciona primero una reserva en la tabla derecha para cancelarla.", "warn");
            return;
        }

        string solicitante = string.IsNullOrWhiteSpace(txtUsuario.Text) ? "Anónimo" : txtUsuario.Text.Trim();
        if (!string.Equals(reserva.Usuario.Trim(), solicitante, StringComparison.OrdinalIgnoreCase))
        {
            ActualizarEstado(
                $"⚠ No autorizado: la reserva #{reserva.Id} pertenece a '{reserva.Usuario}', no a '{solicitante}'.",
                "warn");
            MessageBox.Show(
                $"No puedes cancelar la reserva #{reserva.Id} porque está a nombre de '{reserva.Usuario}' y el solicitante actual es '{solicitante}'.",
                "Solicitante distinto", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        btnCancelar.Enabled = false;
        try
        {
            string usuarioParam = Uri.EscapeDataString(solicitante);
            using var response = await _http.DeleteAsync($"/api/reservas/{reserva.Id}?usuario={usuarioParam}");
            if (response.IsSuccessStatusCode)
            {
                ActualizarEstado($"✓ [204 NoContent] Reserva #{reserva.Id} eliminada correctamente.", "ok");
                await CargarReservasAsync();
            }
            else if (response.StatusCode == HttpStatusCode.Forbidden)
            {
                ActualizarEstado($"⚠ [403 Forbidden] La reserva #{reserva.Id} pertenece a otro solicitante.", "warn");
                MessageBox.Show(
                    $"No se puede cancelar la reserva #{reserva.Id} porque pertenece a otro solicitante.",
                    "Cancelación denegada", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                string err = await response.Content.ReadAsStringAsync();
                ActualizarEstado($"✕ Error {(int)response.StatusCode} al cancelar: {err}", "error");
            }
        }
        catch (Exception ex)
        {
            ActualizarEstado($"✕ Error al cancelar: {ex.Message}", "error");
        }
        finally
        {
            btnCancelar.Enabled = true;
        }
    }

    private async Task EjecutarTestConcurrenciaAsync()
    {
        if (cmbSalas.SelectedItem is not SalaDto sala)
        {
            ActualizarEstado("⚠ No hay salas cargadas. Inicia Reservas.Api y pulsa 'Actualizar Datos'.", "warn");
            return;
        }

        btnTestConcurrencia.Enabled = false;
        HttpResponseMessage[]? respuestas = null;
        try
        {
            string fechaStr = dtpFecha.Value.ToString("yyyy-MM-dd");
            txtLogConcurrencia.AppendText($"[{DateTime.Now:HH:mm:ss}] Iniciando 5 peticiones paralelas sobre '{sala.Nombre}' ({fechaStr} de {cmbHoraInicio.Text} a {cmbHoraFin.Text})...\r\n");
            ActualizarEstado("⚡ Ejecutando 5 peticiones POST simultáneas (Task.WhenAll)...", "warn");

            var tareas = new List<Task<HttpResponseMessage>>();
            for (int i = 1; i <= 5; i++)
            {
                var peticion = new ReservaDto
                {
                    SalaId = sala.Id,
                    Usuario = $"Hilo_Cliente_{i}",
                    Fecha = fechaStr,
                    HoraInicio = cmbHoraInicio.Text,
                    HoraFin = cmbHoraFin.Text,
                    Motivo = "Test Concurrencia Paralela"
                };
                tareas.Add(_http.PostAsJsonAsync("/api/reservas", peticion));
            }

            respuestas = await Task.WhenAll(tareas);

            for (int i = 0; i < respuestas.Length; i++)
            {
                int codigo = (int)respuestas[i].StatusCode;
                string estadoTexto = respuestas[i].StatusCode switch
                {
                    HttpStatusCode.Created => "201 CREATED -> Reserva aceptada (Acceso concedido al recurso compartido)",
                    HttpStatusCode.Conflict => "409 CONFLICT -> Bloqueada por exclusión mutua (Sala ocupada)",
                    _ => $"{codigo} {respuestas[i].ReasonPhrase} -> {await respuestas[i].Content.ReadAsStringAsync()}"
                };
                txtLogConcurrencia.AppendText($"   • Hilo_Cliente_{i + 1}: HTTP {codigo} ({estadoTexto})\r\n");
            }

            int exitos = respuestas.Count(r => r.StatusCode == HttpStatusCode.Created);
            int conflictos = respuestas.Count(r => r.StatusCode == HttpStatusCode.Conflict);

            lblKpiTotal.Text = respuestas.Length.ToString();
            lblKpiExitos.Text = exitos.ToString();
            lblKpiConflictos.Text = conflictos.ToString();

            txtLogConcurrencia.AppendText($"Resumen: {exitos} aceptada(s) | {conflictos} rechazada(s).\r\n--------------------------------------------------------------------------------\r\n");
            await CargarReservasAsync();
            ActualizarEstado($"⚡ Test finalizado → Ganadores: {exitos} | Rechazados por exclusión mutua: {conflictos}", "ok");
        }
        catch (Exception ex)
        {
            txtLogConcurrencia.AppendText($"ERROR: {ex.Message}\r\n");
            ActualizarEstado($"✕ Error en el test de concurrencia: {ex.Message}", "error");
        }
        finally
        {
            if (respuestas != null)
            {
                foreach (var r in respuestas)
                    r.Dispose();
            }
            btnTestConcurrencia.Enabled = true;
        }
    }
}
