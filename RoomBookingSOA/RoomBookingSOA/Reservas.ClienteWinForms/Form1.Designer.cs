namespace Reservas.ClienteWinForms
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblConexionBadge = new System.Windows.Forms.Label();
            this.btnActualizar = new System.Windows.Forms.Button();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.pnlNav = new System.Windows.Forms.Panel();
            this.btnTabConcurrencia = new System.Windows.Forms.Button();
            this.btnTabReservas = new System.Windows.Forms.Button();
            this.pnlEstado = new System.Windows.Forms.Panel();
            this.pnlEstadoAcento = new System.Windows.Forms.Panel();
            this.lblEstado = new System.Windows.Forms.Label();
            this.pnlContenido = new System.Windows.Forms.Panel();
            this.pnlVistaReservas = new System.Windows.Forms.Panel();
            this.tlpReservasLayout = new System.Windows.Forms.TableLayoutPanel();
            this.tlpTablas = new System.Windows.Forms.TableLayoutPanel();
            this.cardSalas = new System.Windows.Forms.Panel();
            this.dgvSalas = new System.Windows.Forms.DataGridView();
            this.pnlHeaderSalas = new System.Windows.Forms.Panel();
            this.lblSubSalas = new System.Windows.Forms.Label();
            this.lblTituloSalas = new System.Windows.Forms.Label();
            this.cardReservas = new System.Windows.Forms.Panel();
            this.dgvReservas = new System.Windows.Forms.DataGridView();
            this.pnlHeaderReservas = new System.Windows.Forms.Panel();
            this.lblContadorReservas = new System.Windows.Forms.Label();
            this.lblTituloReservas = new System.Windows.Forms.Label();
            this.cardGestion = new System.Windows.Forms.Panel();
            this.tlpFormulario = new System.Windows.Forms.TableLayoutPanel();
            this.tlpCampos = new System.Windows.Forms.TableLayoutPanel();
            this.pnlCampoSala = new System.Windows.Forms.Panel();
            this.cmbSalas = new System.Windows.Forms.ComboBox();
            this.lblSala = new System.Windows.Forms.Label();
            this.pnlCampoInicio = new System.Windows.Forms.Panel();
            this.cmbHoraInicio = new System.Windows.Forms.ComboBox();
            this.lblInicio = new System.Windows.Forms.Label();
            this.pnlCampoFin = new System.Windows.Forms.Panel();
            this.cmbHoraFin = new System.Windows.Forms.ComboBox();
            this.lblFin = new System.Windows.Forms.Label();
            this.pnlCampoUsuario = new System.Windows.Forms.Panel();
            this.txtUsuario = new System.Windows.Forms.TextBox();
            this.lblUsuario = new System.Windows.Forms.Label();
            this.pnlCampoMotivo = new System.Windows.Forms.Panel();
            this.txtMotivo = new System.Windows.Forms.TextBox();
            this.lblMotivo = new System.Windows.Forms.Label();
            this.pnlAcciones = new System.Windows.Forms.Panel();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnReservar = new System.Windows.Forms.Button();
            this.lblTituloGestion = new System.Windows.Forms.Label();
            this.pnlFiltroFecha = new System.Windows.Forms.Panel();
            this.btnHoy = new System.Windows.Forms.Button();
            this.dtpFecha = new System.Windows.Forms.DateTimePicker();
            this.lblFecha = new System.Windows.Forms.Label();
            this.pnlVistaConcurrencia = new System.Windows.Forms.Panel();
            this.cardTerminal = new System.Windows.Forms.Panel();
            this.pnlTerminalBody = new System.Windows.Forms.Panel();
            this.txtLogConcurrencia = new System.Windows.Forms.TextBox();
            this.pnlTerminalHeader = new System.Windows.Forms.Panel();
            this.lblTituloLog = new System.Windows.Forms.Label();
            this.tlpKpis = new System.Windows.Forms.TableLayoutPanel();
            this.cardKpiTotal = new System.Windows.Forms.Panel();
            this.lblKpiTotal = new System.Windows.Forms.Label();
            this.lblKpiTotalTitulo = new System.Windows.Forms.Label();
            this.cardKpiExitos = new System.Windows.Forms.Panel();
            this.lblKpiExitos = new System.Windows.Forms.Label();
            this.lblKpiExitosTitulo = new System.Windows.Forms.Label();
            this.cardKpiConflictos = new System.Windows.Forms.Panel();
            this.lblKpiConflictos = new System.Windows.Forms.Label();
            this.lblKpiConflictosTitulo = new System.Windows.Forms.Label();
            this.cardConcurrenciaTop = new System.Windows.Forms.Panel();
            this.btnLimpiarLog = new System.Windows.Forms.Button();
            this.btnTestConcurrencia = new System.Windows.Forms.Button();
            this.lblObjetivoTest = new System.Windows.Forms.Label();
            this.lblInfoConcurrencia = new System.Windows.Forms.Label();
            this.lblTituloConcurrencia = new System.Windows.Forms.Label();

            this.pnlHeader.SuspendLayout();
            this.pnlNav.SuspendLayout();
            this.pnlEstado.SuspendLayout();
            this.pnlContenido.SuspendLayout();
            this.pnlVistaReservas.SuspendLayout();
            this.tlpReservasLayout.SuspendLayout();
            this.tlpTablas.SuspendLayout();
            this.cardSalas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSalas)).BeginInit();
            this.pnlHeaderSalas.SuspendLayout();
            this.cardReservas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReservas)).BeginInit();
            this.pnlHeaderReservas.SuspendLayout();
            this.cardGestion.SuspendLayout();
            this.tlpFormulario.SuspendLayout();
            this.tlpCampos.SuspendLayout();
            this.pnlCampoSala.SuspendLayout();
            this.pnlCampoInicio.SuspendLayout();
            this.pnlCampoFin.SuspendLayout();
            this.pnlCampoUsuario.SuspendLayout();
            this.pnlCampoMotivo.SuspendLayout();
            this.pnlAcciones.SuspendLayout();
            this.pnlFiltroFecha.SuspendLayout();
            this.pnlVistaConcurrencia.SuspendLayout();
            this.cardTerminal.SuspendLayout();
            this.pnlTerminalBody.SuspendLayout();
            this.pnlTerminalHeader.SuspendLayout();
            this.tlpKpis.SuspendLayout();
            this.cardKpiTotal.SuspendLayout();
            this.cardKpiExitos.SuspendLayout();
            this.cardKpiConflictos.SuspendLayout();
            this.cardConcurrenciaTop.SuspendLayout();
            this.SuspendLayout();

            // pnlHeader
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.pnlHeader.Controls.Add(this.lblConexionBadge);
            this.pnlHeader.Controls.Add(this.btnActualizar);
            this.pnlHeader.Controls.Add(this.lblSubtitulo);
            this.pnlHeader.Controls.Add(this.lblTitulo);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1080, 76);
            this.pnlHeader.TabIndex = 0;

            // lblTitulo
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.BackColor = System.Drawing.Color.Transparent;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(22, 13);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(202, 30);
            this.lblTitulo.Text = "RoomBooking SOA";

            // lblSubtitulo
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.BackColor = System.Drawing.Color.Transparent;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblSubtitulo.Location = new System.Drawing.Point(24, 46);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new System.Drawing.Size(376, 15);
            this.lblSubtitulo.Text = "Cliente Windows Forms  •  API REST .NET 10  •  SQLite Concurrente";

            // lblConexionBadge
            this.lblConexionBadge.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblConexionBadge.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblConexionBadge.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblConexionBadge.ForeColor = System.Drawing.Color.FromArgb(251, 191, 36);
            this.lblConexionBadge.Location = new System.Drawing.Point(736, 22);
            this.lblConexionBadge.Name = "lblConexionBadge";
            this.lblConexionBadge.Size = new System.Drawing.Size(152, 32);
            this.lblConexionBadge.Text = "● Conectando...";
            this.lblConexionBadge.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // btnActualizar
            this.btnActualizar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnActualizar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnActualizar.Location = new System.Drawing.Point(902, 20);
            this.btnActualizar.Name = "btnActualizar";
            this.btnActualizar.Size = new System.Drawing.Size(154, 36);
            this.btnActualizar.TabIndex = 0;
            this.btnActualizar.Text = "↻  Actualizar Datos";
            this.btnActualizar.Click += new System.EventHandler(this.btnActualizar_Click);

            // pnlNav
            this.pnlNav.BackColor = System.Drawing.Color.White;
            this.pnlNav.Controls.Add(this.btnTabConcurrencia);
            this.pnlNav.Controls.Add(this.btnTabReservas);
            this.pnlNav.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlNav.Location = new System.Drawing.Point(0, 76);
            this.pnlNav.Name = "pnlNav";
            this.pnlNav.Padding = new System.Windows.Forms.Padding(18, 0, 18, 1);
            this.pnlNav.Size = new System.Drawing.Size(1080, 46);
            this.pnlNav.TabIndex = 1;

            // btnTabReservas
            this.btnTabReservas.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTabReservas.Dock = System.Windows.Forms.DockStyle.Left;
            this.btnTabReservas.FlatAppearance.BorderSize = 0;
            this.btnTabReservas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTabReservas.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnTabReservas.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnTabReservas.Location = new System.Drawing.Point(18, 0);
            this.btnTabReservas.Name = "btnTabReservas";
            this.btnTabReservas.Size = new System.Drawing.Size(210, 45);
            this.btnTabReservas.TabIndex = 0;
            this.btnTabReservas.Text = "📅  Gestión de Reservas";
            this.btnTabReservas.UseVisualStyleBackColor = false;
            this.btnTabReservas.Click += new System.EventHandler(this.btnTabReservas_Click);

            // btnTabConcurrencia
            this.btnTabConcurrencia.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTabConcurrencia.Dock = System.Windows.Forms.DockStyle.Left;
            this.btnTabConcurrencia.FlatAppearance.BorderSize = 0;
            this.btnTabConcurrencia.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTabConcurrencia.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.btnTabConcurrencia.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.btnTabConcurrencia.Location = new System.Drawing.Point(228, 0);
            this.btnTabConcurrencia.Name = "btnTabConcurrencia";
            this.btnTabConcurrencia.Size = new System.Drawing.Size(240, 45);
            this.btnTabConcurrencia.TabIndex = 1;
            this.btnTabConcurrencia.Text = "⚡  Test de Concurrencia SOA";
            this.btnTabConcurrencia.UseVisualStyleBackColor = false;
            this.btnTabConcurrencia.Click += new System.EventHandler(this.btnTabConcurrencia_Click);

            // pnlEstado
            this.pnlEstado.BackColor = System.Drawing.Color.White;
            this.pnlEstado.Controls.Add(this.lblEstado);
            this.pnlEstado.Controls.Add(this.pnlEstadoAcento);
            this.pnlEstado.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlEstado.Location = new System.Drawing.Point(0, 684);
            this.pnlEstado.Name = "pnlEstado";
            this.pnlEstado.Size = new System.Drawing.Size(1080, 36);
            this.pnlEstado.TabIndex = 2;

            // pnlEstadoAcento
            this.pnlEstadoAcento.BackColor = System.Drawing.Color.FromArgb(59, 130, 246);
            this.pnlEstadoAcento.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlEstadoAcento.Location = new System.Drawing.Point(0, 0);
            this.pnlEstadoAcento.Name = "pnlEstadoAcento";
            this.pnlEstadoAcento.Size = new System.Drawing.Size(5, 36);
            this.pnlEstadoAcento.TabIndex = 0;

            // lblEstado
            this.lblEstado.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEstado.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblEstado.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblEstado.Location = new System.Drawing.Point(5, 0);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
            this.lblEstado.Size = new System.Drawing.Size(1075, 36);
            this.lblEstado.Text = "Listo. Conectando con el servidor REST...";
            this.lblEstado.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // pnlContenido
            this.pnlContenido.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.pnlContenido.Controls.Add(this.pnlVistaConcurrencia);
            this.pnlContenido.Controls.Add(this.pnlVistaReservas);
            this.pnlContenido.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContenido.Location = new System.Drawing.Point(0, 122);
            this.pnlContenido.Name = "pnlContenido";
            this.pnlContenido.Size = new System.Drawing.Size(1080, 562);
            this.pnlContenido.TabIndex = 3;

            // pnlVistaReservas
            this.pnlVistaReservas.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.pnlVistaReservas.Controls.Add(this.tlpReservasLayout);
            this.pnlVistaReservas.Controls.Add(this.pnlFiltroFecha);
            this.pnlVistaReservas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlVistaReservas.Location = new System.Drawing.Point(0, 0);
            this.pnlVistaReservas.Name = "pnlVistaReservas";
            this.pnlVistaReservas.Padding = new System.Windows.Forms.Padding(20, 12, 20, 16);
            this.pnlVistaReservas.Size = new System.Drawing.Size(1080, 562);
            this.pnlVistaReservas.TabIndex = 0;

            // pnlFiltroFecha
            this.pnlFiltroFecha.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.pnlFiltroFecha.Controls.Add(this.btnHoy);
            this.pnlFiltroFecha.Controls.Add(this.dtpFecha);
            this.pnlFiltroFecha.Controls.Add(this.lblFecha);
            this.pnlFiltroFecha.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFiltroFecha.Location = new System.Drawing.Point(20, 12);
            this.pnlFiltroFecha.Name = "pnlFiltroFecha";
            this.pnlFiltroFecha.Size = new System.Drawing.Size(1040, 42);
            this.pnlFiltroFecha.TabIndex = 0;

            // lblFecha
            this.lblFecha.AutoSize = true;
            this.lblFecha.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblFecha.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblFecha.Location = new System.Drawing.Point(2, 10);
            this.lblFecha.Name = "lblFecha";
            this.lblFecha.Size = new System.Drawing.Size(123, 17);
            this.lblFecha.Text = "Fecha de consulta:";

            // dtpFecha
            this.dtpFecha.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dtpFecha.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFecha.Location = new System.Drawing.Point(132, 6);
            this.dtpFecha.Name = "dtpFecha";
            this.dtpFecha.Size = new System.Drawing.Size(134, 24);
            this.dtpFecha.TabIndex = 1;
            this.dtpFecha.ValueChanged += new System.EventHandler(this.dtpFecha_ValueChanged);

            // btnHoy
            this.btnHoy.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnHoy.Location = new System.Drawing.Point(276, 5);
            this.btnHoy.Name = "btnHoy";
            this.btnHoy.Size = new System.Drawing.Size(64, 27);
            this.btnHoy.TabIndex = 2;
            this.btnHoy.Text = "Hoy";
            this.btnHoy.Click += new System.EventHandler(this.btnHoy_Click);

            // tlpReservasLayout
            this.tlpReservasLayout.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.tlpReservasLayout.ColumnCount = 1;
            this.tlpReservasLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpReservasLayout.Controls.Add(this.tlpTablas, 0, 0);
            this.tlpReservasLayout.Controls.Add(this.cardGestion, 0, 1);
            this.tlpReservasLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpReservasLayout.Location = new System.Drawing.Point(20, 54);
            this.tlpReservasLayout.Name = "tlpReservasLayout";
            this.tlpReservasLayout.RowCount = 2;
            this.tlpReservasLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpReservasLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 212F));
            this.tlpReservasLayout.Size = new System.Drawing.Size(1040, 492);
            this.tlpReservasLayout.TabIndex = 1;

            // tlpTablas
            this.tlpTablas.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.tlpTablas.ColumnCount = 2;
            this.tlpTablas.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 45F));
            this.tlpTablas.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 55F));
            this.tlpTablas.Controls.Add(this.cardSalas, 0, 0);
            this.tlpTablas.Controls.Add(this.cardReservas, 1, 0);
            this.tlpTablas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpTablas.Location = new System.Drawing.Point(0, 0);
            this.tlpTablas.Margin = new System.Windows.Forms.Padding(0);
            this.tlpTablas.Name = "tlpTablas";
            this.tlpTablas.RowCount = 1;
            this.tlpTablas.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpTablas.Size = new System.Drawing.Size(1040, 280);
            this.tlpTablas.TabIndex = 0;

            // cardSalas
            this.cardSalas.Controls.Add(this.dgvSalas);
            this.cardSalas.Controls.Add(this.pnlHeaderSalas);
            this.cardSalas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardSalas.Location = new System.Drawing.Point(0, 0);
            this.cardSalas.Margin = new System.Windows.Forms.Padding(0, 0, 8, 12);
            this.cardSalas.Name = "cardSalas";
            this.cardSalas.Padding = new System.Windows.Forms.Padding(16, 12, 16, 14);
            this.cardSalas.Size = new System.Drawing.Size(460, 268);
            this.cardSalas.TabIndex = 0;

            // pnlHeaderSalas
            this.pnlHeaderSalas.BackColor = System.Drawing.Color.White;
            this.pnlHeaderSalas.Controls.Add(this.lblSubSalas);
            this.pnlHeaderSalas.Controls.Add(this.lblTituloSalas);
            this.pnlHeaderSalas.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeaderSalas.Location = new System.Drawing.Point(16, 12);
            this.pnlHeaderSalas.Name = "pnlHeaderSalas";
            this.pnlHeaderSalas.Size = new System.Drawing.Size(428, 32);
            this.pnlHeaderSalas.TabIndex = 0;

            // lblTituloSalas
            this.lblTituloSalas.AutoSize = true;
            this.lblTituloSalas.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblTituloSalas.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblTituloSalas.Location = new System.Drawing.Point(0, 4);
            this.lblTituloSalas.Name = "lblTituloSalas";
            this.lblTituloSalas.Size = new System.Drawing.Size(134, 19);
            this.lblTituloSalas.Text = "Catálogo de Salas";

            // lblSubSalas
            this.lblSubSalas.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSubSalas.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblSubSalas.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblSubSalas.Location = new System.Drawing.Point(254, 6);
            this.lblSubSalas.Name = "lblSubSalas";
            this.lblSubSalas.Size = new System.Drawing.Size(172, 16);
            this.lblSubSalas.Text = "Click para seleccionar";
            this.lblSubSalas.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // dgvSalas
            this.dgvSalas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSalas.Location = new System.Drawing.Point(16, 44);
            this.dgvSalas.Name = "dgvSalas";
            this.dgvSalas.Size = new System.Drawing.Size(428, 210);
            this.dgvSalas.TabIndex = 1;
            this.dgvSalas.SelectionChanged += new System.EventHandler(this.dgvSalas_SelectionChanged);

            // cardReservas
            this.cardReservas.Controls.Add(this.dgvReservas);
            this.cardReservas.Controls.Add(this.pnlHeaderReservas);
            this.cardReservas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardReservas.Location = new System.Drawing.Point(476, 0);
            this.cardReservas.Margin = new System.Windows.Forms.Padding(8, 0, 0, 12);
            this.cardReservas.Name = "cardReservas";
            this.cardReservas.Padding = new System.Windows.Forms.Padding(16, 12, 16, 14);
            this.cardReservas.Size = new System.Drawing.Size(564, 268);
            this.cardReservas.TabIndex = 1;

            // pnlHeaderReservas
            this.pnlHeaderReservas.BackColor = System.Drawing.Color.White;
            this.pnlHeaderReservas.Controls.Add(this.lblContadorReservas);
            this.pnlHeaderReservas.Controls.Add(this.lblTituloReservas);
            this.pnlHeaderReservas.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeaderReservas.Location = new System.Drawing.Point(16, 12);
            this.pnlHeaderReservas.Name = "pnlHeaderReservas";
            this.pnlHeaderReservas.Size = new System.Drawing.Size(532, 32);
            this.pnlHeaderReservas.TabIndex = 0;

            // lblTituloReservas
            this.lblTituloReservas.AutoSize = true;
            this.lblTituloReservas.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblTituloReservas.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblTituloReservas.Location = new System.Drawing.Point(0, 4);
            this.lblTituloReservas.Name = "lblTituloReservas";
            this.lblTituloReservas.Size = new System.Drawing.Size(210, 19);
            this.lblTituloReservas.Text = "Reservas Confirmadas del Día";

            // lblContadorReservas
            this.lblContadorReservas.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblContadorReservas.BackColor = System.Drawing.Color.FromArgb(239, 246, 255);
            this.lblContadorReservas.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblContadorReservas.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.lblContadorReservas.Location = new System.Drawing.Point(412, 3);
            this.lblContadorReservas.Name = "lblContadorReservas";
            this.lblContadorReservas.Size = new System.Drawing.Size(118, 22);
            this.lblContadorReservas.Text = "0 reservas";
            this.lblContadorReservas.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // dgvReservas
            this.dgvReservas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvReservas.Location = new System.Drawing.Point(16, 44);
            this.dgvReservas.Name = "dgvReservas";
            this.dgvReservas.Size = new System.Drawing.Size(532, 210);
            this.dgvReservas.TabIndex = 1;

            // cardGestion
            this.cardGestion.Controls.Add(this.tlpFormulario);
            this.cardGestion.Controls.Add(this.lblTituloGestion);
            this.cardGestion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardGestion.Location = new System.Drawing.Point(0, 280);
            this.cardGestion.Margin = new System.Windows.Forms.Padding(0);
            this.cardGestion.Name = "cardGestion";
            this.cardGestion.Padding = new System.Windows.Forms.Padding(18, 12, 18, 14);
            this.cardGestion.Size = new System.Drawing.Size(1040, 212);
            this.cardGestion.TabIndex = 1;

            // lblTituloGestion
            this.lblTituloGestion.BackColor = System.Drawing.Color.White;
            this.lblTituloGestion.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTituloGestion.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblTituloGestion.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblTituloGestion.Location = new System.Drawing.Point(18, 12);
            this.lblTituloGestion.Name = "lblTituloGestion";
            this.lblTituloGestion.Size = new System.Drawing.Size(1004, 28);
            this.lblTituloGestion.Text = "Nueva Reserva / Cancelación";

            // tlpFormulario
            this.tlpFormulario.BackColor = System.Drawing.Color.White;
            this.tlpFormulario.ColumnCount = 2;
            this.tlpFormulario.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 68F));
            this.tlpFormulario.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 32F));
            this.tlpFormulario.Controls.Add(this.tlpCampos, 0, 0);
            this.tlpFormulario.Controls.Add(this.pnlAcciones, 1, 0);
            this.tlpFormulario.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpFormulario.Location = new System.Drawing.Point(18, 40);
            this.tlpFormulario.Name = "tlpFormulario";
            this.tlpFormulario.RowCount = 1;
            this.tlpFormulario.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpFormulario.Size = new System.Drawing.Size(1004, 158);
            this.tlpFormulario.TabIndex = 0;

            // tlpCampos
            this.tlpCampos.BackColor = System.Drawing.Color.White;
            this.tlpCampos.ColumnCount = 3;
            this.tlpCampos.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 44F));
            this.tlpCampos.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 28F));
            this.tlpCampos.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 28F));
            this.tlpCampos.Controls.Add(this.pnlCampoSala, 0, 0);
            this.tlpCampos.Controls.Add(this.pnlCampoInicio, 1, 0);
            this.tlpCampos.Controls.Add(this.pnlCampoFin, 2, 0);
            this.tlpCampos.Controls.Add(this.pnlCampoUsuario, 0, 1);
            this.tlpCampos.Controls.Add(this.pnlCampoMotivo, 1, 1);
            this.tlpCampos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpCampos.Location = new System.Drawing.Point(0, 0);
            this.tlpCampos.Margin = new System.Windows.Forms.Padding(0);
            this.tlpCampos.Name = "tlpCampos";
            this.tlpCampos.RowCount = 2;
            this.tlpCampos.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpCampos.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpCampos.SetColumnSpan(this.pnlCampoMotivo, 2);
            this.tlpCampos.Size = new System.Drawing.Size(682, 158);
            this.tlpCampos.TabIndex = 0;

            // pnlCampoSala
            this.pnlCampoSala.BackColor = System.Drawing.Color.White;
            this.pnlCampoSala.Controls.Add(this.cmbSalas);
            this.pnlCampoSala.Controls.Add(this.lblSala);
            this.pnlCampoSala.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCampoSala.Location = new System.Drawing.Point(0, 0);
            this.pnlCampoSala.Margin = new System.Windows.Forms.Padding(0, 4, 14, 4);
            this.pnlCampoSala.Name = "pnlCampoSala";
            this.pnlCampoSala.Size = new System.Drawing.Size(286, 71);
            this.pnlCampoSala.TabIndex = 0;

            // lblSala
            this.lblSala.AutoSize = true;
            this.lblSala.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSala.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblSala.Location = new System.Drawing.Point(0, 4);
            this.lblSala.Name = "lblSala";
            this.lblSala.Size = new System.Drawing.Size(34, 15);
            this.lblSala.Text = "Sala";

            // cmbSalas
            this.cmbSalas.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbSalas.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSalas.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbSalas.FormattingEnabled = true;
            this.cmbSalas.Location = new System.Drawing.Point(0, 24);
            this.cmbSalas.Name = "cmbSalas";
            this.cmbSalas.Size = new System.Drawing.Size(286, 25);
            this.cmbSalas.TabIndex = 0;
            this.cmbSalas.SelectedIndexChanged += new System.EventHandler(this.HorarioOSala_Changed);

            // pnlCampoInicio
            this.pnlCampoInicio.BackColor = System.Drawing.Color.White;
            this.pnlCampoInicio.Controls.Add(this.cmbHoraInicio);
            this.pnlCampoInicio.Controls.Add(this.lblInicio);
            this.pnlCampoInicio.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCampoInicio.Location = new System.Drawing.Point(300, 4);
            this.pnlCampoInicio.Margin = new System.Windows.Forms.Padding(0, 4, 14, 4);
            this.pnlCampoInicio.Name = "pnlCampoInicio";
            this.pnlCampoInicio.Size = new System.Drawing.Size(177, 71);
            this.pnlCampoInicio.TabIndex = 1;

            // lblInicio
            this.lblInicio.AutoSize = true;
            this.lblInicio.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblInicio.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblInicio.Location = new System.Drawing.Point(0, 4);
            this.lblInicio.Name = "lblInicio";
            this.lblInicio.Size = new System.Drawing.Size(71, 15);
            this.lblInicio.Text = "Hora Inicio";

            // cmbHoraInicio
            this.cmbHoraInicio.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbHoraInicio.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbHoraInicio.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbHoraInicio.FormattingEnabled = true;
            this.cmbHoraInicio.Location = new System.Drawing.Point(0, 24);
            this.cmbHoraInicio.Name = "cmbHoraInicio";
            this.cmbHoraInicio.Size = new System.Drawing.Size(177, 25);
            this.cmbHoraInicio.TabIndex = 1;
            this.cmbHoraInicio.SelectedIndexChanged += new System.EventHandler(this.HorarioOSala_Changed);

            // pnlCampoFin
            this.pnlCampoFin.BackColor = System.Drawing.Color.White;
            this.pnlCampoFin.Controls.Add(this.cmbHoraFin);
            this.pnlCampoFin.Controls.Add(this.lblFin);
            this.pnlCampoFin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCampoFin.Location = new System.Drawing.Point(491, 4);
            this.pnlCampoFin.Margin = new System.Windows.Forms.Padding(0, 4, 14, 4);
            this.pnlCampoFin.Name = "pnlCampoFin";
            this.pnlCampoFin.Size = new System.Drawing.Size(177, 71);
            this.pnlCampoFin.TabIndex = 2;

            // lblFin
            this.lblFin.AutoSize = true;
            this.lblFin.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblFin.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblFin.Location = new System.Drawing.Point(0, 4);
            this.lblFin.Name = "lblFin";
            this.lblFin.Size = new System.Drawing.Size(57, 15);
            this.lblFin.Text = "Hora Fin";

            // cmbHoraFin
            this.cmbHoraFin.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbHoraFin.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbHoraFin.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbHoraFin.FormattingEnabled = true;
            this.cmbHoraFin.Location = new System.Drawing.Point(0, 24);
            this.cmbHoraFin.Name = "cmbHoraFin";
            this.cmbHoraFin.Size = new System.Drawing.Size(177, 25);
            this.cmbHoraFin.TabIndex = 2;
            this.cmbHoraFin.SelectedIndexChanged += new System.EventHandler(this.HorarioOSala_Changed);

            // pnlCampoUsuario
            this.pnlCampoUsuario.BackColor = System.Drawing.Color.White;
            this.pnlCampoUsuario.Controls.Add(this.txtUsuario);
            this.pnlCampoUsuario.Controls.Add(this.lblUsuario);
            this.pnlCampoUsuario.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCampoUsuario.Location = new System.Drawing.Point(0, 83);
            this.pnlCampoUsuario.Margin = new System.Windows.Forms.Padding(0, 4, 14, 4);
            this.pnlCampoUsuario.Name = "pnlCampoUsuario";
            this.pnlCampoUsuario.Size = new System.Drawing.Size(286, 71);
            this.pnlCampoUsuario.TabIndex = 3;

            // lblUsuario
            this.lblUsuario.AutoSize = true;
            this.lblUsuario.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblUsuario.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblUsuario.Location = new System.Drawing.Point(0, 4);
            this.lblUsuario.Name = "lblUsuario";
            this.lblUsuario.Size = new System.Drawing.Size(68, 15);
            this.lblUsuario.Text = "Solicitante";

            // txtUsuario
            this.txtUsuario.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtUsuario.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtUsuario.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtUsuario.Location = new System.Drawing.Point(0, 24);
            this.txtUsuario.Name = "txtUsuario";
            this.txtUsuario.Size = new System.Drawing.Size(286, 25);
            this.txtUsuario.TabIndex = 3;
            this.txtUsuario.Text = "Alumno_1";

            // pnlCampoMotivo
            this.pnlCampoMotivo.BackColor = System.Drawing.Color.White;
            this.pnlCampoMotivo.Controls.Add(this.txtMotivo);
            this.pnlCampoMotivo.Controls.Add(this.lblMotivo);
            this.pnlCampoMotivo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCampoMotivo.Location = new System.Drawing.Point(300, 83);
            this.pnlCampoMotivo.Margin = new System.Windows.Forms.Padding(0, 4, 14, 4);
            this.pnlCampoMotivo.Name = "pnlCampoMotivo";
            this.pnlCampoMotivo.Size = new System.Drawing.Size(368, 71);
            this.pnlCampoMotivo.TabIndex = 4;

            // lblMotivo
            this.lblMotivo.AutoSize = true;
            this.lblMotivo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblMotivo.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblMotivo.Location = new System.Drawing.Point(0, 4);
            this.lblMotivo.Name = "lblMotivo";
            this.lblMotivo.Size = new System.Drawing.Size(48, 15);
            this.lblMotivo.Text = "Motivo";

            // txtMotivo
            this.txtMotivo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtMotivo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMotivo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtMotivo.Location = new System.Drawing.Point(0, 24);
            this.txtMotivo.Name = "txtMotivo";
            this.txtMotivo.Size = new System.Drawing.Size(368, 25);
            this.txtMotivo.TabIndex = 4;
            this.txtMotivo.Text = "Práctica Sistemas Distribuidos";

            // pnlAcciones
            this.pnlAcciones.BackColor = System.Drawing.Color.White;
            this.pnlAcciones.Controls.Add(this.btnCancelar);
            this.pnlAcciones.Controls.Add(this.btnReservar);
            this.pnlAcciones.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlAcciones.Location = new System.Drawing.Point(682, 0);
            this.pnlAcciones.Margin = new System.Windows.Forms.Padding(0);
            this.pnlAcciones.Name = "pnlAcciones";
            this.pnlAcciones.Padding = new System.Windows.Forms.Padding(12, 16, 0, 8);
            this.pnlAcciones.Size = new System.Drawing.Size(322, 158);
            this.pnlAcciones.TabIndex = 1;

            // btnReservar
            this.btnReservar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.btnReservar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnReservar.Location = new System.Drawing.Point(14, 18);
            this.btnReservar.Name = "btnReservar";
            this.btnReservar.Size = new System.Drawing.Size(306, 46);
            this.btnReservar.TabIndex = 0;
            this.btnReservar.Text = "✓  Confirmar Reserva";
            this.btnReservar.Click += new System.EventHandler(this.btnReservar_Click);

            // btnCancelar
            this.btnCancelar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancelar.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnCancelar.Location = new System.Drawing.Point(14, 78);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(306, 44);
            this.btnCancelar.TabIndex = 1;
            this.btnCancelar.Text = "✕  Cancelar Reserva Seleccionada";
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);

            // pnlVistaConcurrencia
            this.pnlVistaConcurrencia.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.pnlVistaConcurrencia.Controls.Add(this.cardTerminal);
            this.pnlVistaConcurrencia.Controls.Add(this.tlpKpis);
            this.pnlVistaConcurrencia.Controls.Add(this.cardConcurrenciaTop);
            this.pnlVistaConcurrencia.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlVistaConcurrencia.Location = new System.Drawing.Point(0, 0);
            this.pnlVistaConcurrencia.Name = "pnlVistaConcurrencia";
            this.pnlVistaConcurrencia.Padding = new System.Windows.Forms.Padding(20, 16, 20, 16);
            this.pnlVistaConcurrencia.Size = new System.Drawing.Size(1080, 562);
            this.pnlVistaConcurrencia.TabIndex = 1;
            this.pnlVistaConcurrencia.Visible = false;

            // cardConcurrenciaTop
            this.cardConcurrenciaTop.Controls.Add(this.btnLimpiarLog);
            this.cardConcurrenciaTop.Controls.Add(this.btnTestConcurrencia);
            this.cardConcurrenciaTop.Controls.Add(this.lblObjetivoTest);
            this.cardConcurrenciaTop.Controls.Add(this.lblInfoConcurrencia);
            this.cardConcurrenciaTop.Controls.Add(this.lblTituloConcurrencia);
            this.cardConcurrenciaTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.cardConcurrenciaTop.Location = new System.Drawing.Point(20, 16);
            this.cardConcurrenciaTop.Name = "cardConcurrenciaTop";
            this.cardConcurrenciaTop.Padding = new System.Windows.Forms.Padding(18, 14, 18, 14);
            this.cardConcurrenciaTop.Size = new System.Drawing.Size(1040, 152);
            this.cardConcurrenciaTop.TabIndex = 0;

            // lblTituloConcurrencia
            this.lblTituloConcurrencia.AutoSize = true;
            this.lblTituloConcurrencia.BackColor = System.Drawing.Color.White;
            this.lblTituloConcurrencia.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTituloConcurrencia.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblTituloConcurrencia.Location = new System.Drawing.Point(18, 12);
            this.lblTituloConcurrencia.Name = "lblTituloConcurrencia";
            this.lblTituloConcurrencia.Size = new System.Drawing.Size(277, 20);
            this.lblTituloConcurrencia.Text = "Demostración de Exclusión Mutua SOA";

            // lblInfoConcurrencia
            this.lblInfoConcurrencia.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lblInfoConcurrencia.BackColor = System.Drawing.Color.White;
            this.lblInfoConcurrencia.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            this.lblInfoConcurrencia.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblInfoConcurrencia.Location = new System.Drawing.Point(18, 36);
            this.lblInfoConcurrencia.Name = "lblInfoConcurrencia";
            this.lblInfoConcurrencia.Size = new System.Drawing.Size(1000, 36);
            this.lblInfoConcurrencia.Text = "Lanza 5 peticiones HTTP POST en paralelo (Task.WhenAll) intentando reservar la misma sala, fecha y franja horaria. El servidor protege la sección crítica en SQLite mediante SemaphoreSlim para garantizar un único ganador.";

            // lblObjetivoTest
            this.lblObjetivoTest.AutoSize = true;
            this.lblObjetivoTest.BackColor = System.Drawing.Color.White;
            this.lblObjetivoTest.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblObjetivoTest.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.lblObjetivoTest.Location = new System.Drawing.Point(18, 74);
            this.lblObjetivoTest.Name = "lblObjetivoTest";
            this.lblObjetivoTest.Size = new System.Drawing.Size(248, 15);
            this.lblObjetivoTest.Text = "Objetivo seleccionado: pendiente de carga";

            // btnTestConcurrencia
            this.btnTestConcurrencia.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnTestConcurrencia.Location = new System.Drawing.Point(18, 98);
            this.btnTestConcurrencia.Name = "btnTestConcurrencia";
            this.btnTestConcurrencia.Size = new System.Drawing.Size(310, 40);
            this.btnTestConcurrencia.TabIndex = 0;
            this.btnTestConcurrencia.Text = "⚡  Simular 5 Reservas Simultáneas";
            this.btnTestConcurrencia.Click += new System.EventHandler(this.btnTestConcurrencia_Click);

            // btnLimpiarLog
            this.btnLimpiarLog.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Bold);
            this.btnLimpiarLog.Location = new System.Drawing.Point(342, 98);
            this.btnLimpiarLog.Name = "btnLimpiarLog";
            this.btnLimpiarLog.Size = new System.Drawing.Size(160, 40);
            this.btnLimpiarLog.TabIndex = 1;
            this.btnLimpiarLog.Text = "Limpiar Consola";
            this.btnLimpiarLog.Click += new System.EventHandler(this.btnLimpiarLog_Click);

            // tlpKpis
            this.tlpKpis.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.tlpKpis.ColumnCount = 3;
            this.tlpKpis.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlpKpis.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlpKpis.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33334F));
            this.tlpKpis.Controls.Add(this.cardKpiTotal, 0, 0);
            this.tlpKpis.Controls.Add(this.cardKpiExitos, 1, 0);
            this.tlpKpis.Controls.Add(this.cardKpiConflictos, 2, 0);
            this.tlpKpis.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpKpis.Location = new System.Drawing.Point(20, 168);
            this.tlpKpis.Name = "tlpKpis";
            this.tlpKpis.Padding = new System.Windows.Forms.Padding(0, 12, 0, 12);
            this.tlpKpis.RowCount = 1;
            this.tlpKpis.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpKpis.Size = new System.Drawing.Size(1040, 100);
            this.tlpKpis.TabIndex = 1;

            // cardKpiTotal
            this.cardKpiTotal.Controls.Add(this.lblKpiTotal);
            this.cardKpiTotal.Controls.Add(this.lblKpiTotalTitulo);
            this.cardKpiTotal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardKpiTotal.Location = new System.Drawing.Point(0, 12);
            this.cardKpiTotal.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.cardKpiTotal.Name = "cardKpiTotal";
            this.cardKpiTotal.Padding = new System.Windows.Forms.Padding(16, 10, 16, 10);
            this.cardKpiTotal.Size = new System.Drawing.Size(338, 76);
            this.cardKpiTotal.TabIndex = 0;

            // lblKpiTotalTitulo
            this.lblKpiTotalTitulo.AutoSize = true;
            this.lblKpiTotalTitulo.BackColor = System.Drawing.Color.White;
            this.lblKpiTotalTitulo.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblKpiTotalTitulo.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblKpiTotalTitulo.Location = new System.Drawing.Point(16, 11);
            this.lblKpiTotalTitulo.Name = "lblKpiTotalTitulo";
            this.lblKpiTotalTitulo.Size = new System.Drawing.Size(134, 13);
            this.lblKpiTotalTitulo.Text = "PETICIONES PARALELAS";

            // lblKpiTotal
            this.lblKpiTotal.AutoSize = true;
            this.lblKpiTotal.BackColor = System.Drawing.Color.White;
            this.lblKpiTotal.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblKpiTotal.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblKpiTotal.Location = new System.Drawing.Point(14, 30);
            this.lblKpiTotal.Name = "lblKpiTotal";
            this.lblKpiTotal.Size = new System.Drawing.Size(34, 37);
            this.lblKpiTotal.Text = "—";

            // cardKpiExitos
            this.cardKpiExitos.Controls.Add(this.lblKpiExitos);
            this.cardKpiExitos.Controls.Add(this.lblKpiExitosTitulo);
            this.cardKpiExitos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardKpiExitos.Location = new System.Drawing.Point(354, 12);
            this.cardKpiExitos.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.cardKpiExitos.Name = "cardKpiExitos";
            this.cardKpiExitos.Padding = new System.Windows.Forms.Padding(16, 10, 16, 10);
            this.cardKpiExitos.Size = new System.Drawing.Size(330, 76);
            this.cardKpiExitos.TabIndex = 1;

            // lblKpiExitosTitulo
            this.lblKpiExitosTitulo.AutoSize = true;
            this.lblKpiExitosTitulo.BackColor = System.Drawing.Color.White;
            this.lblKpiExitosTitulo.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblKpiExitosTitulo.ForeColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.lblKpiExitosTitulo.Location = new System.Drawing.Point(16, 11);
            this.lblKpiExitosTitulo.Name = "lblKpiExitosTitulo";
            this.lblKpiExitosTitulo.Size = new System.Drawing.Size(147, 13);
            this.lblKpiExitosTitulo.Text = "ACEPTADAS (201 CREATED)";

            // lblKpiExitos
            this.lblKpiExitos.AutoSize = true;
            this.lblKpiExitos.BackColor = System.Drawing.Color.White;
            this.lblKpiExitos.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblKpiExitos.ForeColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.lblKpiExitos.Location = new System.Drawing.Point(14, 30);
            this.lblKpiExitos.Name = "lblKpiExitos";
            this.lblKpiExitos.Size = new System.Drawing.Size(34, 37);
            this.lblKpiExitos.Text = "—";

            // cardKpiConflictos
            this.cardKpiConflictos.Controls.Add(this.lblKpiConflictos);
            this.cardKpiConflictos.Controls.Add(this.lblKpiConflictosTitulo);
            this.cardKpiConflictos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardKpiConflictos.Location = new System.Drawing.Point(700, 12);
            this.cardKpiConflictos.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.cardKpiConflictos.Name = "cardKpiConflictos";
            this.cardKpiConflictos.Padding = new System.Windows.Forms.Padding(16, 10, 16, 10);
            this.cardKpiConflictos.Size = new System.Drawing.Size(340, 76);
            this.cardKpiConflictos.TabIndex = 2;

            // lblKpiConflictosTitulo
            this.lblKpiConflictosTitulo.AutoSize = true;
            this.lblKpiConflictosTitulo.BackColor = System.Drawing.Color.White;
            this.lblKpiConflictosTitulo.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblKpiConflictosTitulo.ForeColor = System.Drawing.Color.FromArgb(217, 119, 6);
            this.lblKpiConflictosTitulo.Location = new System.Drawing.Point(16, 11);
            this.lblKpiConflictosTitulo.Name = "lblKpiConflictosTitulo";
            this.lblKpiConflictosTitulo.Size = new System.Drawing.Size(166, 13);
            this.lblKpiConflictosTitulo.Text = "BLOQUEADAS (409 CONFLICT)";

            // lblKpiConflictos
            this.lblKpiConflictos.AutoSize = true;
            this.lblKpiConflictos.BackColor = System.Drawing.Color.White;
            this.lblKpiConflictos.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblKpiConflictos.ForeColor = System.Drawing.Color.FromArgb(180, 83, 9);
            this.lblKpiConflictos.Location = new System.Drawing.Point(14, 30);
            this.lblKpiConflictos.Name = "lblKpiConflictos";
            this.lblKpiConflictos.Size = new System.Drawing.Size(34, 37);
            this.lblKpiConflictos.Text = "—";

            // cardTerminal
            this.cardTerminal.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.cardTerminal.Controls.Add(this.pnlTerminalBody);
            this.cardTerminal.Controls.Add(this.pnlTerminalHeader);
            this.cardTerminal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardTerminal.Location = new System.Drawing.Point(20, 268);
            this.cardTerminal.Name = "cardTerminal";
            this.cardTerminal.Padding = new System.Windows.Forms.Padding(1);
            this.cardTerminal.Size = new System.Drawing.Size(1040, 278);
            this.cardTerminal.TabIndex = 2;

            // pnlTerminalHeader
            this.pnlTerminalHeader.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.pnlTerminalHeader.Controls.Add(this.lblTituloLog);
            this.pnlTerminalHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTerminalHeader.Location = new System.Drawing.Point(1, 1);
            this.pnlTerminalHeader.Name = "pnlTerminalHeader";
            this.pnlTerminalHeader.Size = new System.Drawing.Size(1038, 34);
            this.pnlTerminalHeader.TabIndex = 0;

            // lblTituloLog
            this.lblTituloLog.AutoSize = true;
            this.lblTituloLog.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTituloLog.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.lblTituloLog.Location = new System.Drawing.Point(14, 8);
            this.lblTituloLog.Name = "lblTituloLog";
            this.lblTituloLog.Size = new System.Drawing.Size(324, 15);
            this.lblTituloLog.Text = "●  ●  ●    Registro de peticiones paralelas en tiempo real";

            // pnlTerminalBody
            this.pnlTerminalBody.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.pnlTerminalBody.Controls.Add(this.txtLogConcurrencia);
            this.pnlTerminalBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTerminalBody.Location = new System.Drawing.Point(1, 35);
            this.pnlTerminalBody.Name = "pnlTerminalBody";
            this.pnlTerminalBody.Padding = new System.Windows.Forms.Padding(14, 10, 14, 10);
            this.pnlTerminalBody.Size = new System.Drawing.Size(1038, 242);
            this.pnlTerminalBody.TabIndex = 1;

            // txtLogConcurrencia
            this.txtLogConcurrencia.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.txtLogConcurrencia.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtLogConcurrencia.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtLogConcurrencia.Font = new System.Drawing.Font("Consolas", 10F);
            this.txtLogConcurrencia.ForeColor = System.Drawing.Color.FromArgb(52, 211, 153);
            this.txtLogConcurrencia.Location = new System.Drawing.Point(14, 10);
            this.txtLogConcurrencia.Multiline = true;
            this.txtLogConcurrencia.Name = "txtLogConcurrencia";
            this.txtLogConcurrencia.ReadOnly = true;
            this.txtLogConcurrencia.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtLogConcurrencia.Size = new System.Drawing.Size(1010, 222);
            this.txtLogConcurrencia.TabIndex = 0;

            // Form1
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ClientSize = new System.Drawing.Size(1080, 720);
            this.Controls.Add(this.pnlContenido);
            this.Controls.Add(this.pnlNav);
            this.Controls.Add(this.pnlEstado);
            this.Controls.Add(this.pnlHeader);
            this.MinimumSize = new System.Drawing.Size(960, 660);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "RoomBooking SOA — Cliente Distribuido (.NET REST)";
            this.Load += new System.EventHandler(this.Form1_Load);

            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlNav.ResumeLayout(false);
            this.pnlEstado.ResumeLayout(false);
            this.pnlContenido.ResumeLayout(false);
            this.pnlVistaReservas.ResumeLayout(false);
            this.tlpReservasLayout.ResumeLayout(false);
            this.tlpTablas.ResumeLayout(false);
            this.cardSalas.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSalas)).EndInit();
            this.pnlHeaderSalas.ResumeLayout(false);
            this.pnlHeaderSalas.PerformLayout();
            this.cardReservas.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvReservas)).EndInit();
            this.pnlHeaderReservas.ResumeLayout(false);
            this.pnlHeaderReservas.PerformLayout();
            this.cardGestion.ResumeLayout(false);
            this.tlpFormulario.ResumeLayout(false);
            this.tlpCampos.ResumeLayout(false);
            this.pnlCampoSala.ResumeLayout(false);
            this.pnlCampoSala.PerformLayout();
            this.pnlCampoInicio.ResumeLayout(false);
            this.pnlCampoInicio.PerformLayout();
            this.pnlCampoFin.ResumeLayout(false);
            this.pnlCampoFin.PerformLayout();
            this.pnlCampoUsuario.ResumeLayout(false);
            this.pnlCampoUsuario.PerformLayout();
            this.pnlCampoMotivo.ResumeLayout(false);
            this.pnlCampoMotivo.PerformLayout();
            this.pnlAcciones.ResumeLayout(false);
            this.pnlFiltroFecha.ResumeLayout(false);
            this.pnlFiltroFecha.PerformLayout();
            this.pnlVistaConcurrencia.ResumeLayout(false);
            this.cardTerminal.ResumeLayout(false);
            this.pnlTerminalBody.ResumeLayout(false);
            this.pnlTerminalBody.PerformLayout();
            this.pnlTerminalHeader.ResumeLayout(false);
            this.pnlTerminalHeader.PerformLayout();
            this.tlpKpis.ResumeLayout(false);
            this.cardKpiTotal.ResumeLayout(false);
            this.cardKpiTotal.PerformLayout();
            this.cardKpiExitos.ResumeLayout(false);
            this.cardKpiExitos.PerformLayout();
            this.cardKpiConflictos.ResumeLayout(false);
            this.cardKpiConflictos.PerformLayout();
            this.cardConcurrenciaTop.ResumeLayout(false);
            this.cardConcurrenciaTop.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblConexionBadge;
        private System.Windows.Forms.Button btnActualizar;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Panel pnlNav;
        private System.Windows.Forms.Button btnTabReservas;
        private System.Windows.Forms.Button btnTabConcurrencia;
        private System.Windows.Forms.Panel pnlEstado;
        private System.Windows.Forms.Panel pnlEstadoAcento;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.Panel pnlContenido;
        private System.Windows.Forms.Panel pnlVistaReservas;
        private System.Windows.Forms.Panel pnlFiltroFecha;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.DateTimePicker dtpFecha;
        private System.Windows.Forms.Button btnHoy;
        private System.Windows.Forms.TableLayoutPanel tlpReservasLayout;
        private System.Windows.Forms.TableLayoutPanel tlpTablas;
        private System.Windows.Forms.Panel cardSalas;
        private System.Windows.Forms.Panel pnlHeaderSalas;
        private System.Windows.Forms.Label lblTituloSalas;
        private System.Windows.Forms.Label lblSubSalas;
        private System.Windows.Forms.DataGridView dgvSalas;
        private System.Windows.Forms.Panel cardReservas;
        private System.Windows.Forms.Panel pnlHeaderReservas;
        private System.Windows.Forms.Label lblTituloReservas;
        private System.Windows.Forms.Label lblContadorReservas;
        private System.Windows.Forms.DataGridView dgvReservas;
        private System.Windows.Forms.Panel cardGestion;
        private System.Windows.Forms.Label lblTituloGestion;
        private System.Windows.Forms.TableLayoutPanel tlpFormulario;
        private System.Windows.Forms.TableLayoutPanel tlpCampos;
        private System.Windows.Forms.Panel pnlCampoSala;
        private System.Windows.Forms.Label lblSala;
        private System.Windows.Forms.ComboBox cmbSalas;
        private System.Windows.Forms.Panel pnlCampoInicio;
        private System.Windows.Forms.Label lblInicio;
        private System.Windows.Forms.ComboBox cmbHoraInicio;
        private System.Windows.Forms.Panel pnlCampoFin;
        private System.Windows.Forms.Label lblFin;
        private System.Windows.Forms.ComboBox cmbHoraFin;
        private System.Windows.Forms.Panel pnlCampoUsuario;
        private System.Windows.Forms.Label lblUsuario;
        private System.Windows.Forms.TextBox txtUsuario;
        private System.Windows.Forms.Panel pnlCampoMotivo;
        private System.Windows.Forms.Label lblMotivo;
        private System.Windows.Forms.TextBox txtMotivo;
        private System.Windows.Forms.Panel pnlAcciones;
        private System.Windows.Forms.Button btnReservar;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Panel pnlVistaConcurrencia;
        private System.Windows.Forms.Panel cardConcurrenciaTop;
        private System.Windows.Forms.Label lblTituloConcurrencia;
        private System.Windows.Forms.Label lblInfoConcurrencia;
        private System.Windows.Forms.Label lblObjetivoTest;
        private System.Windows.Forms.Button btnTestConcurrencia;
        private System.Windows.Forms.Button btnLimpiarLog;
        private System.Windows.Forms.TableLayoutPanel tlpKpis;
        private System.Windows.Forms.Panel cardKpiTotal;
        private System.Windows.Forms.Label lblKpiTotalTitulo;
        private System.Windows.Forms.Label lblKpiTotal;
        private System.Windows.Forms.Panel cardKpiExitos;
        private System.Windows.Forms.Label lblKpiExitosTitulo;
        private System.Windows.Forms.Label lblKpiExitos;
        private System.Windows.Forms.Panel cardKpiConflictos;
        private System.Windows.Forms.Label lblKpiConflictosTitulo;
        private System.Windows.Forms.Label lblKpiConflictos;
        private System.Windows.Forms.Panel cardTerminal;
        private System.Windows.Forms.Panel pnlTerminalHeader;
        private System.Windows.Forms.Label lblTituloLog;
        private System.Windows.Forms.Panel pnlTerminalBody;
        private System.Windows.Forms.TextBox txtLogConcurrencia;
    }
}
