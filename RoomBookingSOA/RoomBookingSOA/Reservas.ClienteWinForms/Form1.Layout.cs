namespace Reservas.ClienteWinForms;

public partial class Form1
{
    private Panel pnlHeader = null!, pnlNav = null!, pnlEstado = null!, pnlEstadoAcento = null!, pnlContenido = null!;
    private Label lblConexionBadge = null!, lblEstado = null!, lblContadorReservas = null!, lblRangoSemana = null!;
    private Label lblKpiSalas = null!, lblKpiReservasDia = null!, lblKpiHorasDia = null!, lblKpiSalaTop = null!;
    private Button btnActualizar = null!, btnHoy = null!, btnReservar = null!, btnCancelar = null!;
    private Button btnTabReservas = null!, btnTabCalendario = null!;
    private Button btnSemanaAnt = null!, btnSemanaHoy = null!, btnSemanaSig = null!;
    private Panel pnlVistaReservas = null!, pnlVistaCalendario = null!;
    private Panel cardSalas = null!, cardReservas = null!, cardGestion = null!, cardCalendario = null!;
    private readonly List<Panel> _kpiReservasCards = new();
    private FlowLayoutPanel pnlLeyendaSalas = null!;
    private DataGridView dgvSalas = null!, dgvReservas = null!;
    private DateTimePicker dtpFechaConsulta = null!, dtpFechaReserva = null!;
    private ComboBox cmbSalas = null!, cmbHoraInicio = null!, cmbHoraFin = null!;
    private TextBox txtDni = null!, txtMotivo = null!;
    private TableLayoutPanel PanelReservaGrid = null!;
    private CalendarioSemanalControl calendarioSemanal = null!;

    private void ConstruirInterfaz()
    {
        pnlHeader = new Panel { Dock = DockStyle.Top, Height = 74, BackColor = Color.FromArgb(15, 23, 42) };
        var lblTitulo = new Label { Text = "Reservas de Salas", Font = new Font("Segoe UI", 16f, FontStyle.Bold), ForeColor = Color.White, BackColor = Color.Transparent, Location = new Point(22, 21), AutoSize = true };
        lblConexionBadge = new Label { Text = "● Conectando...", Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = Color.FromArgb(251, 191, 36), BackColor = Color.FromArgb(30, 41, 59), Size = new Size(152, 32), Location = new Point(776, 21), TextAlign = ContentAlignment.MiddleCenter, Anchor = AnchorStyles.Top | AnchorStyles.Right };
        btnActualizar = new Button { Text = "↻  Actualizar Datos", Font = new Font("Segoe UI", 9f, FontStyle.Bold), Size = new Size(154, 36), Location = new Point(942, 19), Anchor = AnchorStyles.Top | AnchorStyles.Right };
        btnActualizar.Click += btnActualizar_Click;
        pnlHeader.Controls.AddRange(new Control[] { lblConexionBadge, btnActualizar, lblTitulo });

        pnlNav = new Panel { Dock = DockStyle.Top, Height = 44, BackColor = Color.White, Padding = new Padding(18, 0, 18, 1) };
        btnTabCalendario = CrearTabButton("🗓️  Calendario Semanal", 200, btnTabCalendario_Click);
        btnTabReservas = CrearTabButton("📅  Gestión de Reservas", 205, btnTabReservas_Click);
        pnlNav.Controls.AddRange(new Control[] { btnTabCalendario, btnTabReservas });

        pnlEstado = new Panel { Dock = DockStyle.Bottom, Height = 36, BackColor = Color.White };
        pnlEstadoAcento = new Panel { Dock = DockStyle.Left, Width = 5, BackColor = Color.FromArgb(59, 130, 246) };
        lblEstado = new Label { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9f, FontStyle.Bold), ForeColor = Color.FromArgb(15, 23, 42), Padding = new Padding(12, 0, 12, 0), Text = "Listo. Conectando con el servidor REST...", TextAlign = ContentAlignment.MiddleLeft };
        pnlEstado.Controls.AddRange(new Control[] { lblEstado, pnlEstadoAcento });

        pnlContenido = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(241, 245, 249) };
        ConstruirVistaReservas();
        ConstruirVistaCalendario();
        pnlContenido.Controls.AddRange(new Control[] { pnlVistaCalendario, pnlVistaReservas });

        Controls.AddRange(new Control[] { pnlContenido, pnlNav, pnlEstado, pnlHeader });
    }

    private void ConstruirVistaReservas()
    {
        pnlVistaReservas = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(241, 245, 249), Padding = new Padding(18, 10, 18, 12) };

        var pnlFiltro = new Panel { Dock = DockStyle.Top, Height = 38, BackColor = Color.FromArgb(241, 245, 249) };
        var lblFecha = new Label { Text = "Consulta de disponibilidad:", Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), ForeColor = Color.FromArgb(51, 65, 85), Location = new Point(2, 8), AutoSize = true };
        dtpFechaConsulta = new DateTimePicker { Font = new Font("Segoe UI", 9.5f), Format = DateTimePickerFormat.Short, Location = new Point(190, 5), Size = new Size(130, 24) };
        dtpFechaConsulta.ValueChanged += dtpFechaConsulta_ValueChanged;
        btnHoy = new Button { Text = "Hoy", Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), Location = new Point(328, 4), Size = new Size(64, 27) };
        btnHoy.Click += btnHoy_Click;
        pnlFiltro.Controls.AddRange(new Control[] { lblFecha, dtpFechaConsulta, btnHoy });

        var tlpKpis = new TableLayoutPanel { Dock = DockStyle.Top, Height = 82, ColumnCount = 4, RowCount = 1, Padding = new Padding(0, 4, 0, 8), BackColor = Color.FromArgb(241, 245, 249) };
        for (int i = 0; i < 4; i++) tlpKpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
        tlpKpis.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        tlpKpis.Controls.Add(CrearTarjetaKpi("SALAS ACTIVAS", out lblKpiSalas, Color.FromArgb(37, 99, 235), 0), 0, 0);
        tlpKpis.Controls.Add(CrearTarjetaKpi("RESERVAS DEL DÍA", out lblKpiReservasDia, Color.FromArgb(5, 150, 105), 1), 1, 0);
        tlpKpis.Controls.Add(CrearTarjetaKpi("HORAS RESERVADAS", out lblKpiHorasDia, Color.FromArgb(217, 119, 6), 2), 2, 0);
        tlpKpis.Controls.Add(CrearTarjetaKpi("SALA MÁS OCUPADA", out lblKpiSalaTop, Color.FromArgb(124, 58, 237), 3, 13f), 3, 0);

        var tlpLayout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, BackColor = Color.FromArgb(241, 245, 249) };
        tlpLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        tlpLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        tlpLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 206f));

        var tlpTablas = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Margin = new Padding(0) };
        tlpTablas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44f));
        tlpTablas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 56f));
        tlpTablas.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

        cardSalas = new Panel { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 8, 10), Padding = new Padding(14, 10, 14, 12) };
        var hdrSalas = new Panel { Dock = DockStyle.Top, Height = 28, BackColor = Color.White };
        hdrSalas.Controls.Add(new Label { Text = "Catálogo de Salas", Font = new Font("Segoe UI", 10f, FontStyle.Bold), ForeColor = Color.FromArgb(15, 23, 42), Location = new Point(0, 3), AutoSize = true });
        hdrSalas.Controls.Add(new Label { Text = "Click para seleccionar", Font = new Font("Segoe UI", 8.5f), ForeColor = Color.FromArgb(100, 116, 139), Size = new Size(160, 18), Location = new Point(250, 5), Anchor = AnchorStyles.Top | AnchorStyles.Right, TextAlign = ContentAlignment.MiddleRight });
        dgvSalas = new DataGridView { Dock = DockStyle.Fill };
        dgvSalas.SelectionChanged += dgvSalas_SelectionChanged;
        cardSalas.Controls.AddRange(new Control[] { dgvSalas, hdrSalas });

        cardReservas = new Panel { Dock = DockStyle.Fill, Margin = new Padding(8, 0, 0, 10), Padding = new Padding(14, 10, 14, 12) };
        var hdrReservas = new Panel { Dock = DockStyle.Top, Height = 28, BackColor = Color.White };
        hdrReservas.Controls.Add(new Label { Text = "Reservas Confirmadas del Día", Font = new Font("Segoe UI", 10f, FontStyle.Bold), ForeColor = Color.FromArgb(15, 23, 42), Location = new Point(0, 3), AutoSize = true });
        lblContadorReservas = new Label { Text = "0 reservas", Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = Color.FromArgb(37, 99, 235), BackColor = Color.FromArgb(239, 246, 255), Size = new Size(116, 22), Location = new Point(400, 2), Anchor = AnchorStyles.Top | AnchorStyles.Right, TextAlign = ContentAlignment.MiddleCenter };
        hdrReservas.Controls.Add(lblContadorReservas);
        dgvReservas = new DataGridView { Dock = DockStyle.Fill };
        cardReservas.Controls.AddRange(new Control[] { dgvReservas, hdrReservas });

        tlpTablas.Controls.Add(cardSalas, 0, 0);
        tlpTablas.Controls.Add(cardReservas, 1, 0);

        ConstruirFormularioReserva();
        tlpLayout.Controls.Add(tlpTablas, 0, 0);
        tlpLayout.Controls.Add(cardGestion, 0, 1);

        pnlVistaReservas.Controls.AddRange(new Control[] { tlpLayout, tlpKpis, pnlFiltro });
    }

    private void ConstruirFormularioReserva()
    {
        cardGestion = new Panel { Dock = DockStyle.Fill, Margin = new Padding(0), Padding = new Padding(16, 10, 16, 12) };
        var lblTit = new Label { Dock = DockStyle.Top, Height = 26, BackColor = Color.White, Text = "Nueva Reserva / Cancelación  (Campos con * obligatorios)", Font = new Font("Segoe UI", 10f, FontStyle.Bold), ForeColor = Color.FromArgb(15, 23, 42) };

        PanelReservaGrid = new TableLayoutPanel { Dock = DockStyle.Fill, BackColor = Color.White, ColumnCount = 3, RowCount = 2, Margin = new Padding(0) };
        PanelReservaGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34f));
        PanelReservaGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32f));
        PanelReservaGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34f));
        PanelReservaGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
        PanelReservaGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));

        cmbSalas = new ComboBox { Dock = DockStyle.Top, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10f) };
        cmbSalas.SelectedIndexChanged += HorarioOSala_Changed;

        dtpFechaReserva = new DateTimePicker { Dock = DockStyle.Top, Format = DateTimePickerFormat.Short, Font = new Font("Segoe UI", 10f) };

        var pnlHoras = new TableLayoutPanel { Dock = DockStyle.Top, Height = 28, ColumnCount = 3, RowCount = 1, BackColor = Color.White, Margin = new Padding(0) };
        pnlHoras.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46f));
        pnlHoras.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 8f));
        pnlHoras.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46f));
        cmbHoraInicio = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10f) };
        cmbHoraFin = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10f) };
        pnlHoras.Controls.Add(cmbHoraInicio, 0, 0);
        pnlHoras.Controls.Add(new Label { Text = "–", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 10f, FontStyle.Bold) }, 1, 0);
        pnlHoras.Controls.Add(cmbHoraFin, 2, 0);

        txtDni = new TextBox { Dock = DockStyle.Top, BorderStyle = BorderStyle.FixedSingle, Font = new Font("Segoe UI", 10f), PlaceholderText = "Ej: 12345678A" };
        txtMotivo = new TextBox { Dock = DockStyle.Top, BorderStyle = BorderStyle.FixedSingle, Font = new Font("Segoe UI", 10f), Text = "Práctica Sistemas Distribuidos" };

        var pnlBotones = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, BackColor = Color.White, Padding = new Padding(0, 16, 0, 4) };
        pnlBotones.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 54f));
        pnlBotones.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46f));
        btnReservar = new Button { Dock = DockStyle.Fill, Text = "✓  Confirmar Reserva", Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), Margin = new Padding(0, 0, 6, 0) };
        btnCancelar = new Button { Dock = DockStyle.Fill, Text = "✕  Cancelar", Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), Margin = new Padding(6, 0, 0, 0) };
        btnReservar.Click += btnReservar_Click;
        btnCancelar.Click += btnCancelar_Click;
        pnlBotones.Controls.Add(btnReservar, 0, 0);
        pnlBotones.Controls.Add(btnCancelar, 1, 0);

        PanelReservaGrid.Controls.Add(CrearCampo("Sala *", cmbSalas), 0, 0);
        PanelReservaGrid.Controls.Add(CrearCampo("Fecha *", dtpFechaReserva), 1, 0);
        PanelReservaGrid.Controls.Add(CrearCampo("Horario * (Inicio – Fin)", pnlHoras), 2, 0);
        PanelReservaGrid.Controls.Add(CrearCampo("DNI *", txtDni), 0, 1);
        PanelReservaGrid.Controls.Add(CrearCampo("Motivo", txtMotivo), 1, 1);
        PanelReservaGrid.Controls.Add(pnlBotones, 2, 1);

        cardGestion.Controls.AddRange(new Control[] { PanelReservaGrid, lblTit });
    }

    private void ConstruirVistaCalendario()
    {
        pnlVistaCalendario = new Panel { Dock = DockStyle.Fill, Visible = false, BackColor = Color.FromArgb(241, 245, 249), Padding = new Padding(18, 12, 18, 14) };

        var pnlTop = new Panel { Dock = DockStyle.Top, Height = 46, BackColor = Color.FromArgb(241, 245, 249) };
        btnSemanaAnt = new Button { Text = "◀  Anterior", Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), Size = new Size(96, 30), Location = new Point(0, 6) };
        btnSemanaHoy = new Button { Text = "Semana Actual", Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), Size = new Size(116, 30), Location = new Point(104, 6) };
        btnSemanaSig = new Button { Text = "Siguiente  ▶", Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), Size = new Size(96, 30), Location = new Point(228, 6) };
        btnSemanaAnt.Click += async (_, _) => await CambiarSemanaAsync(-7);
        btnSemanaHoy.Click += async (_, _) => { _lunesSemana = CalendarioSemanalControl.ObtenerLunes(DateTime.Today); await CargarCalendarioSemanalAsync(); };
        btnSemanaSig.Click += async (_, _) => await CambiarSemanaAsync(7);

        lblRangoSemana = new Label { Text = "Semana actual", Font = new Font("Segoe UI", 10f, FontStyle.Bold), ForeColor = Color.FromArgb(15, 23, 42), Location = new Point(340, 10), AutoSize = true };
        pnlTop.Controls.AddRange(new Control[] { btnSemanaAnt, btnSemanaHoy, btnSemanaSig, lblRangoSemana });

        pnlLeyendaSalas = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 44, FlowDirection = FlowDirection.LeftToRight, WrapContents = true, BackColor = Color.Transparent, Padding = new Padding(0, 0, 0, 4) };

        cardCalendario = new Panel { Dock = DockStyle.Fill, Padding = new Padding(12) };
        calendarioSemanal = new CalendarioSemanalControl { Dock = DockStyle.Fill };
        calendarioSemanal.ReservaClick += (_, r) => MostrarDetalleReserva(r);
        cardCalendario.Controls.Add(calendarioSemanal);

        pnlVistaCalendario.Controls.AddRange(new Control[] { cardCalendario, pnlLeyendaSalas, pnlTop });
    }

    private Button CrearTabButton(string text, int width, EventHandler onClick)
    {
        var btn = new Button { Text = text, Dock = DockStyle.Left, Width = width, Cursor = Cursors.Hand, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5f), ForeColor = Color.FromArgb(100, 116, 139), UseVisualStyleBackColor = false };
        btn.FlatAppearance.BorderSize = 0;
        btn.Click += onClick;
        return btn;
    }

    private static Panel CrearCampo(string etiqueta, Control control)
    {
        var p = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Margin = new Padding(0, 2, 12, 2) };
        var lbl = new Label { Text = etiqueta, Dock = DockStyle.Top, Height = 19, Font = new Font("Segoe UI", 8.75f, FontStyle.Bold), ForeColor = Color.FromArgb(71, 85, 105) };
        p.Controls.AddRange(new Control[] { control, lbl });
        return p;
    }

    private Panel CrearTarjetaKpi(string titulo, out Label lblValor, Color colorValor, int colIndex, float fontSize = 18f)
    {
        var card = new Panel { Dock = DockStyle.Fill, Margin = new Padding(colIndex == 0 ? 0 : 6, 0, 6, 0), Padding = new Padding(14, 8, 14, 8) };
        var lblTit = new Label { Text = titulo, Dock = DockStyle.Top, Height = 16, BackColor = Color.White, Font = new Font("Segoe UI", 7.75f, FontStyle.Bold), ForeColor = Color.FromArgb(100, 116, 139) };
        lblValor = new Label { Text = "—", Dock = DockStyle.Fill, BackColor = Color.White, Font = new Font("Segoe UI", fontSize, FontStyle.Bold), ForeColor = colorValor, TextAlign = ContentAlignment.MiddleLeft };
        card.Controls.AddRange(new Control[] { lblValor, lblTit });
        _kpiReservasCards.Add(card);
        return card;
    }
}
