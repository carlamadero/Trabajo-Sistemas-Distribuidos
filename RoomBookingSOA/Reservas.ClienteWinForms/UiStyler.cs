using System.Drawing.Drawing2D;
using System.Reflection;

namespace Reservas.ClienteWinForms;

internal static class UiStyler
{
    public static GraphicsPath CrearRutaRedondeada(Rectangle rect, int radio)
    {
        var path = new GraphicsPath();
        if (rect.Width <= 0 || rect.Height <= 0)
        {
            path.AddRectangle(rect);
            return path;
        }

        int d = Math.Min(radio * 2, Math.Min(rect.Width, rect.Height));
        var arc = new Rectangle(rect.Location, new Size(d, d));

        path.AddArc(arc, 180, 90);
        arc.X = rect.Right - d;
        path.AddArc(arc, 270, 90);
        arc.Y = rect.Bottom - d;
        path.AddArc(arc, 0, 90);
        arc.X = rect.Left;
        path.AddArc(arc, 90, 90);
        path.CloseFigure();
        return path;
    }

    public static void AplicarTarjeta(Panel panel, Color fondo, Color borde, int radio = 12)
    {
        panel.BackColor = Color.Transparent;
        HabilitarDoubleBuffer(panel);

        panel.Paint += (_, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = new Rectangle(0, 0, panel.Width - 1, panel.Height - 1);
            if (rect.Width <= 1 || rect.Height <= 1) return;

            using var path = CrearRutaRedondeada(rect, radio);
            using var brush = new SolidBrush(fondo);
            using var pen = new Pen(borde, 1f);
            e.Graphics.FillPath(brush, path);
            e.Graphics.DrawPath(pen, path);
        };

        panel.Resize += (_, _) => panel.Invalidate();
    }

    public static void AplicarGradienteHeader(Panel header, Color inicio, Color fin)
    {
        HabilitarDoubleBuffer(header);
        header.Paint += (_, e) =>
        {
            if (header.Width <= 0 || header.Height <= 0) return;
            using var brush = new LinearGradientBrush(header.ClientRectangle, inicio, fin, LinearGradientMode.Horizontal);
            e.Graphics.FillRectangle(brush, header.ClientRectangle);

            using var accentPen = new Pen(Color.FromArgb(59, 130, 246), 2f);
            e.Graphics.DrawLine(accentPen, 0, header.Height - 1, header.Width, header.Height - 1);
        };
    }

    public static void AplicarBotonRedondeado(Button btn, Color fondoNormal, Color fondoHover, Color texto, int radio = 8, Color? fondoExterior = null)
    {
        btn.FlatStyle = FlatStyle.Flat;
        btn.FlatAppearance.BorderSize = 0;
        btn.UseVisualStyleBackColor = false;
        btn.Cursor = Cursors.Hand;

        bool hover = false;
        bool pressed = false;

        btn.MouseEnter += (_, _) => { hover = true; btn.Invalidate(); };
        btn.MouseLeave += (_, _) => { hover = false; pressed = false; btn.Invalidate(); };
        btn.MouseDown += (_, _) => { pressed = true; btn.Invalidate(); };
        btn.MouseUp += (_, _) => { pressed = false; btn.Invalidate(); };
        btn.EnabledChanged += (_, _) => btn.Invalidate();

        btn.Paint += (_, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Color outerBg = fondoExterior ?? (btn.Parent?.BackColor is { } c && c != Color.Transparent ? c : Color.White);
            e.Graphics.Clear(outerBg);

            Color fill = !btn.Enabled
                ? Color.FromArgb(148, 163, 184)
                : pressed
                    ? ControlPaint.Dark(fondoHover, 0.08f)
                    : hover
                        ? fondoHover
                        : fondoNormal;

            var rect = new Rectangle(0, 0, btn.Width - 1, btn.Height - 1);
            using var path = CrearRutaRedondeada(rect, radio);
            using var brush = new SolidBrush(fill);
            e.Graphics.FillPath(brush, path);

            Color fg = btn.Enabled ? texto : Color.FromArgb(241, 245, 249);
            TextRenderer.DrawText(
                e.Graphics,
                btn.Text,
                btn.Font,
                btn.ClientRectangle,
                fg,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        };
    }

    public static void AplicarEstiloTabla(DataGridView dgv)
    {
        HabilitarDoubleBuffer(dgv);

        dgv.BorderStyle = BorderStyle.None;
        dgv.BackgroundColor = Color.White;
        dgv.GridColor = Color.FromArgb(226, 232, 240);
        dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        dgv.EnableHeadersVisualStyles = false;
        dgv.RowHeadersVisible = false;
        dgv.AllowUserToAddRows = false;
        dgv.AllowUserToDeleteRows = false;
        dgv.AllowUserToResizeRows = false;
        dgv.MultiSelect = false;
        dgv.ReadOnly = true;
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgv.ColumnHeadersHeight = 36;
        dgv.RowTemplate.Height = 34;

        dgv.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.FromArgb(248, 250, 252),
            ForeColor = Color.FromArgb(71, 85, 105),
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            SelectionBackColor = Color.FromArgb(248, 250, 252),
            SelectionForeColor = Color.FromArgb(71, 85, 105),
            Padding = new Padding(8, 0, 8, 0),
            Alignment = DataGridViewContentAlignment.MiddleLeft
        };

        dgv.DefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.White,
            ForeColor = Color.FromArgb(15, 23, 42),
            Font = new Font("Segoe UI", 9.25F),
            SelectionBackColor = Color.FromArgb(219, 234, 254),
            SelectionForeColor = Color.FromArgb(30, 58, 138),
            Padding = new Padding(8, 0, 8, 0),
            Alignment = DataGridViewContentAlignment.MiddleLeft
        };

        dgv.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.FromArgb(248, 250, 252),
            ForeColor = Color.FromArgb(15, 23, 42),
            Font = new Font("Segoe UI", 9.25F),
            SelectionBackColor = Color.FromArgb(219, 234, 254),
            SelectionForeColor = Color.FromArgb(30, 58, 138),
            Padding = new Padding(8, 0, 8, 0),
            Alignment = DataGridViewContentAlignment.MiddleLeft
        };
    }

    public static void HabilitarDoubleBuffer(Control control)
    {
        typeof(Control)
            .GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic)
            ?.SetValue(control, true, null);
    }
}
