using System.Drawing.Drawing2D;

namespace Reservas.ClienteWinForms;

/// <summary>
/// Rejilla horaria semanal (lunes a viernes, 08:00-20:00) renderizada con GDI+.
/// </summary>
public sealed class CalendarioSemanalControl : Control
{
    private const int HoraInicio = 8;
    private const int HoraFin = 20;
    private const int MinutosTotales = (HoraFin - HoraInicio) * 60;
    private const int AnchoHoras = 62;
    private const int AltoCabecera = 42;
    private const int PaddingInferior = 10;

    private static readonly string[] NombresDias = { "Lunes", "Martes", "Miércoles", "Jueves", "Viernes" };
    private static readonly Color[] PaletaSalas =
    {
        Color.FromArgb(37, 99, 235),
        Color.FromArgb(5, 150, 105),
        Color.FromArgb(217, 119, 6),
        Color.FromArgb(124, 58, 237),
        Color.FromArgb(8, 145, 178),
        Color.FromArgb(219, 39, 119),
        Color.FromArgb(220, 38, 38),
        Color.FromArgb(79, 70, 229),
        Color.FromArgb(13, 148, 136),
        Color.FromArgb(234, 88, 12),
        Color.FromArgb(101, 163, 13),
        Color.FromArgb(147, 51, 234),
        Color.FromArgb(2, 132, 199)
    };

    private readonly List<ReservaDto>[] _dias = Enumerable.Range(0, 5).Select(_ => new List<ReservaDto>()).ToArray();
    private readonly List<(RectangleF Rect, ReservaDto Reserva)> _bloques = new();
    private DateTime _lunesSemana = ObtenerLunes(DateTime.Today);
    private int? _hoveredId;

    public event EventHandler<ReservaDto>? ReservaClick;

    public CalendarioSemanalControl()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        BackColor = Color.White;
        Font = new Font("Segoe UI", 8.5f);
    }

    public static DateTime ObtenerLunes(DateTime fecha)
    {
        int diff = ((int)fecha.DayOfWeek - (int)DayOfWeek.Monday + 7) % 7;
        return fecha.Date.AddDays(-diff);
    }

    public static Color ColorParaSala(int salaId) =>
        PaletaSalas[Math.Abs(salaId - 1) % PaletaSalas.Length];

    public void CargarSemana(DateTime lunesSemana, IReadOnlyList<List<ReservaDto>> reservasPorDia)
    {
        _lunesSemana = lunesSemana.Date;
        for (int i = 0; i < 5; i++)
        {
            _dias[i].Clear();
            if (i < reservasPorDia.Count && reservasPorDia[i] != null)
                _dias[i].AddRange(reservasPorDia[i]);
        }
        _hoveredId = null;
        Invalidate();
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        var hit = _bloques.LastOrDefault(b => b.Rect.Contains(e.Location));
        int? nuevoId = hit.Reserva?.Id;
        Cursor = hit.Reserva != null ? Cursors.Hand : Cursors.Default;
        if (nuevoId != _hoveredId)
        {
            _hoveredId = nuevoId;
            Invalidate();
        }
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        Cursor = Cursors.Default;
        if (_hoveredId != null)
        {
            _hoveredId = null;
            Invalidate();
        }
    }

    protected override void OnMouseClick(MouseEventArgs e)
    {
        base.OnMouseClick(e);
        var hit = _bloques.LastOrDefault(b => b.Rect.Contains(e.Location));
        if (hit.Reserva != null)
            ReservaClick?.Invoke(this, hit.Reserva);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        _bloques.Clear();
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Color.White);

        float bodyW = Math.Max(100, Width - AnchoHoras);
        float dayW = bodyW / 5f;
        float bodyH = Math.Max(100, Height - AltoCabecera - PaddingInferior);

        DibujarRejillaYCabecera(g, dayW, bodyH);
        for (int d = 0; d < 5; d++)
            DibujarReservasDia(g, d, AnchoHoras + d * dayW, dayW, bodyH);
    }

    private void DibujarRejillaYCabecera(Graphics g, float dayW, float bodyH)
    {
        using var headerBrush = new SolidBrush(Color.FromArgb(248, 250, 252));
        g.FillRectangle(headerBrush, 0, 0, Width, AltoCabecera);

        using var borderPen = new Pen(Color.FromArgb(226, 232, 240), 1f);
        using var halfPen = new Pen(Color.FromArgb(241, 245, 249), 1f) { DashStyle = DashStyle.Dot };
        using var fontHora = new Font("Segoe UI", 8f, FontStyle.Bold);
        using var fontDia = new Font("Segoe UI", 9f, FontStyle.Bold);
        using var fontSub = new Font("Segoe UI", 8f);

        for (int h = HoraInicio; h <= HoraFin; h++)
        {
            float y = AltoCabecera + (h - HoraInicio) / (float)(HoraFin - HoraInicio) * bodyH;
            g.DrawLine(borderPen, AnchoHoras, y, Width, y);
            TextRenderer.DrawText(g, $"{h:00}:00", fontHora,
                new Rectangle(4, (int)y - 8, AnchoHoras - 10, 16),
                Color.FromArgb(100, 116, 139), TextFormatFlags.Right | TextFormatFlags.VerticalCenter);

            if (h < HoraFin)
            {
                float yHalf = y + bodyH / ((HoraFin - HoraInicio) * 2f);
                g.DrawLine(halfPen, AnchoHoras, yHalf, Width, yHalf);
            }
        }

        for (int d = 0; d < 5; d++)
        {
            float x = AnchoHoras + d * dayW;
            DateTime dia = _lunesSemana.AddDays(d);
            bool esHoy = dia.Date == DateTime.Today;

            if (esHoy)
            {
                using var hoyBg = new SolidBrush(Color.FromArgb(239, 246, 255));
                g.FillRectangle(hoyBg, x, 0, dayW, AltoCabecera);
                using var hoyColBg = new SolidBrush(Color.FromArgb(248, 250, 255));
                g.FillRectangle(hoyColBg, x, AltoCabecera + 1, dayW, bodyH - 1);
            }

            g.DrawLine(borderPen, x, 0, x, AltoCabecera + bodyH);
            Color fg = esHoy ? Color.FromArgb(37, 99, 235) : Color.FromArgb(15, 23, 42);
            TextRenderer.DrawText(g, NombresDias[d], fontDia,
                new Rectangle((int)x + 6, 4, (int)dayW - 12, 18), fg,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            TextRenderer.DrawText(g, dia.ToString("dd/MM"), fontSub,
                new Rectangle((int)x + 6, 22, (int)dayW - 12, 16),
                esHoy ? fg : Color.FromArgb(100, 116, 139),
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        g.DrawLine(borderPen, 0, AltoCabecera, Width, AltoCabecera);
    }

    private void DibujarReservasDia(Graphics g, int diaIdx, float dayX, float dayW, float bodyH)
    {
        var items = _dias[diaIdx]
            .Select(r => (Reserva: r, Ini: ParseMinutos(r.HoraInicio), Fin: ParseMinutos(r.HoraFin)))
            .Where(x => x.Fin > x.Ini)
            .OrderBy(x => x.Ini).ThenBy(x => x.Fin).ThenBy(x => x.Reserva.Id)
            .ToList();

        foreach (var layout in CalcularColumnasParalelas(items))
        {
            const float pad = 4f;
            const float gap = 3f;
            float availW = Math.Max(16f, dayW - pad * 2 - gap * (layout.TotalCols - 1));
            float w = availW / layout.TotalCols;
            float x = dayX + pad + layout.Col * (w + gap);
            float y = AltoCabecera + (layout.Ini - HoraInicio * 60) / (float)MinutosTotales * bodyH + 1f;
            float h = Math.Max(22f, (layout.Fin - layout.Ini) / (float)MinutosTotales * bodyH - 2f);

            var rect = new RectangleF(x, y, w, h);
            DibujarBloque(g, rect, layout.Reserva);
            _bloques.Add((rect, layout.Reserva));
        }
    }

    private void DibujarBloque(Graphics g, RectangleF rect, ReservaDto r)
    {
        Color baseColor = ColorParaSala(r.SalaId);
        bool hover = _hoveredId == r.Id;
        Color fill = hover ? ControlPaint.Dark(baseColor, 0.12f) : baseColor;
        Color border = ControlPaint.Dark(baseColor, 0.25f);

        var intRect = Rectangle.Round(rect);
        using var path = UiStyler.CrearRutaRedondeada(intRect, 6);
        using var brush = new SolidBrush(fill);
        using var pen = new Pen(border, hover ? 2f : 1f);
        g.FillPath(brush, path);
        g.DrawPath(pen, path);

        using var accentBrush = new SolidBrush(border);
        g.FillRectangle(accentBrush, rect.X + 1, rect.Y + 4, 3.5f, Math.Max(6, rect.Height - 8));

        var prevClip = g.Clip;
        g.SetClip(new RectangleF(rect.X + 7, rect.Y + 2, Math.Max(4, rect.Width - 10), Math.Max(4, rect.Height - 4)));
        using var fTitle = new Font("Segoe UI", 8f, FontStyle.Bold);
        using var fSub = new Font("Segoe UI", 7.5f);

        int textW = Math.Max(10, (int)rect.Width - 11);
        TextRenderer.DrawText(g, r.NombreSala, fTitle, new Rectangle((int)rect.X + 7, (int)rect.Y + 3, textW, 15),
            Color.White, TextFormatFlags.Left | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);

        if (rect.Height >= 34)
        {
            TextRenderer.DrawText(g, $"{r.HoraInicio}-{r.HoraFin} · {r.Usuario}", fSub,
                new Rectangle((int)rect.X + 7, (int)rect.Y + 18, textW, 14),
                Color.FromArgb(241, 245, 249), TextFormatFlags.Left | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
        }
        g.Clip = prevClip;
    }

    private static List<(ReservaDto Reserva, int Ini, int Fin, int Col, int TotalCols)> CalcularColumnasParalelas(
        List<(ReservaDto Reserva, int Ini, int Fin)> items)
    {
        var resultado = new List<(ReservaDto, int, int, int, int)>();
        int idx = 0;
        while (idx < items.Count)
        {
            int clusterEnd = items[idx].Fin;
            int endIdx = idx + 1;
            while (endIdx < items.Count && items[endIdx].Ini < clusterEnd)
            {
                clusterEnd = Math.Max(clusterEnd, items[endIdx].Fin);
                endIdx++;
            }

            var colEnds = new List<int>();
            var asignados = new List<(ReservaDto R, int Ini, int Fin, int Col)>();
            for (int k = idx; k < endIdx; k++)
            {
                var item = items[k];
                int col = colEnds.FindIndex(fin => fin <= item.Ini);
                if (col < 0)
                {
                    col = colEnds.Count;
                    colEnds.Add(item.Fin);
                }
                else
                {
                    colEnds[col] = item.Fin;
                }
                asignados.Add((item.Reserva, item.Ini, item.Fin, col));
            }

            int totalCols = Math.Max(1, colEnds.Count);
            foreach (var a in asignados)
                resultado.Add((a.R, a.Ini, a.Fin, a.Col, totalCols));

            idx = endIdx;
        }
        return resultado;
    }

    private static int ParseMinutos(string hhmm)
    {
        if (!TimeSpan.TryParse(hhmm, out var ts)) return 0;
        return Math.Clamp((int)ts.TotalMinutes, HoraInicio * 60, HoraFin * 60);
    }
}
