using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.Globalization;

namespace FitZoneGym
{
    public enum PaperOrientation { Auto, Portrait, Landscape }

    /// <summary>
    /// Prints a report table on paper (header, summary box, table that continues on the next pages, footer with page numbers).
    /// The same PrintDocument is used by the on-screen preview (ReportPreviewForm) and by the printer, so what you see is what is printed.
    /// All measurements below are in points (1/72 inch).
    /// </summary>
    public sealed class ReportPrinter : IDisposable
    {
        private const float PtPerUnit = 0.72f;          // 1/100 inch (printer units) -> points
        private const float FooterHeight = 26f;
        private static readonly Color Brand = Color.FromArgb(255, 106, 0);

        private readonly string _title, _period, _summary, _preparedBy, _printed;
        private readonly string[] _headers;
        private readonly string[][] _rows;
        private readonly bool[] _right;
        private readonly PrintDocument _doc = new PrintDocument();
        private readonly Font _brandF, _subF, _titleF, _metaF, _sumF, _hdrF, _cellF, _footF, _emptyF;

        private float[] _natural;
        private Layout _layout;
        private int _page;
        private int _lastPages;
        private PaperOrientation _orientation = PaperOrientation.Auto;

        private sealed class Layout
        {
            public string Key;
            public float X, Y, W, H, RowH, HdrH, FirstTop, ContTop, SummaryH;
            public float[] ColX, ColW;
            public int RowsFirst, RowsNext, Pages;
        }

        public ReportPrinter(string title, string period, string summary, string preparedBy, string[] headers, string[][] rows, bool[] rightAligned)
        {
            _title = title ?? "Report";
            _period = period ?? "";
            _summary = summary ?? "";
            _preparedBy = string.IsNullOrWhiteSpace(preparedBy) ? "-" : preparedBy;
            _printed = DateTime.Now.ToString("MMM d, yyyy h:mm tt", CultureInfo.InvariantCulture);
            _headers = headers;
            _rows = rows;
            _right = rightAligned;

            bool many = headers.Length > 7;
            _brandF = new Font("Segoe UI", 20f, FontStyle.Bold, GraphicsUnit.Point);
            _subF = new Font("Segoe UI", 9f, FontStyle.Regular, GraphicsUnit.Point);
            _titleF = new Font("Segoe UI", 15f, FontStyle.Bold, GraphicsUnit.Point);
            _metaF = new Font("Segoe UI", 9f, FontStyle.Regular, GraphicsUnit.Point);
            _sumF = new Font("Segoe UI", 10f, FontStyle.Bold, GraphicsUnit.Point);
            _hdrF = new Font("Segoe UI", many ? 8f : 9f, FontStyle.Bold, GraphicsUnit.Point);
            _cellF = new Font("Segoe UI", many ? 8f : 9f, FontStyle.Regular, GraphicsUnit.Point);
            _footF = new Font("Segoe UI", 8f, FontStyle.Regular, GraphicsUnit.Point);
            _emptyF = new Font("Segoe UI", 10f, FontStyle.Italic, GraphicsUnit.Point);

            _doc.DocumentName = _title;
            _doc.BeginPrint += (s, e) => { _layout = null; _page = 0; };
            _doc.PrintPage += OnPrintPage;
            try { _doc.DefaultPageSettings.Margins = new Margins(60, 60, 60, 60); } catch (InvalidPrinterException) { }
            ApplyOrientation();
        }

        public string Title { get { return _title; } }
        public PrintDocument Document { get { return _doc; } }

        /// <summary>Builds a printer from what the grid is showing right now (visible columns, current sort order, formatted values).</summary>
        public static ReportPrinter FromGrid(DataGridView grid, string title, string period, string summary, string preparedBy)
        {
            var cols = grid.Columns.Cast<DataGridViewColumn>().Where(c => c.Visible).OrderBy(c => c.DisplayIndex).ToList();
            var headers = cols.Select(c => c.HeaderText).ToArray();
            var right = cols.Select(c => c.DefaultCellStyle.Alignment == DataGridViewContentAlignment.MiddleRight || IsNumeric(c.ValueType)).ToArray();
            var rows = new List<string[]>();
            foreach (DataGridViewRow r in grid.Rows)
            {
                if (r.IsNewRow) continue;
                rows.Add(cols.Select(c => Convert.ToString(r.Cells[c.Index].FormattedValue, CultureInfo.InvariantCulture) ?? "").ToArray());
            }
            return new ReportPrinter(title, period, summary, preparedBy, headers, rows.ToArray(), right);
        }

        private static bool IsNumeric(Type t)
        {
            if (t == null) return false;
            t = Nullable.GetUnderlyingType(t) ?? t;
            return t == typeof(int) || t == typeof(long) || t == typeof(short) || t == typeof(decimal) || t == typeof(double) || t == typeof(float);
        }

        // ---- paper settings -----------------------------------------------------------------
        public PaperOrientation Orientation
        {
            get { return _orientation; }
            set { _orientation = value; ApplyOrientation(); }
        }

        private void ApplyOrientation()
        {
            _layout = null;
            _lastPages = 0;
            try
            {
                bool landscape = _orientation == PaperOrientation.Landscape || (_orientation == PaperOrientation.Auto && NeedsLandscape());
                _doc.DefaultPageSettings.Landscape = landscape;
            }
            catch (InvalidPrinterException) { }
        }

        /// <summary>Auto mode: wide tables go on a landscape page.</summary>
        private bool NeedsLandscape()
        {
            using (var bmp = new Bitmap(1, 1))
            using (var g = Graphics.FromImage(bmp))
            {
                g.PageUnit = GraphicsUnit.Point;
                float total = Natural(g).Sum();
                var ps = _doc.DefaultPageSettings;
                float paperW = ps.PaperSize.Width * PtPerUnit;       // PaperSize is always the portrait width
                float usable = paperW - (ps.Margins.Left + ps.Margins.Right) * PtPerUnit;
                return total > usable;
            }
        }

        public int PageCount
        {
            get
            {
                if (_lastPages > 0) return _lastPages;
                try
                {
                    using (var bmp = new Bitmap(1, 1))
                    using (var g = Graphics.FromImage(bmp))
                    {
                        g.PageUnit = GraphicsUnit.Point;
                        return BuildLayout(g, _doc.DefaultPageSettings).Pages;
                    }
                }
                catch (InvalidPrinterException) { return 1; }
            }
        }

        public bool PageSetup(IWin32Window owner)
        {
            using (var dlg = new PageSetupDialog { Document = _doc, AllowOrientation = false, AllowPrinter = true })
            {
                if (dlg.ShowDialog(owner) != DialogResult.OK) return false;
            }
            _layout = null;
            _lastPages = 0;
            return true;
        }

        public bool PrintWithDialog(IWin32Window owner)
        {
            using (var dlg = new PrintDialog { Document = _doc, AllowSomePages = false, AllowSelection = false, UseEXDialog = true })
            {
                if (dlg.ShowDialog(owner) != DialogResult.OK) return false;
            }
            _doc.Print();
            return true;
        }

        // ---- layout -------------------------------------------------------------------------
        private static float Measure(Graphics g, string s, Font f)
        {
            return string.IsNullOrEmpty(s) ? 0f : g.MeasureString(s, f, 10000, StringFormat.GenericTypographic).Width;
        }

        private float[] Natural(Graphics g)
        {
            if (_natural != null) return _natural;
            var w = new float[_headers.Length];
            for (int c = 0; c < w.Length; c++)
            {
                float max = Measure(g, _headers[c], _hdrF);
                for (int r = 0; r < _rows.Length && r < 400; r++) max = Math.Max(max, Measure(g, _rows[r][c], _cellF));
                w[c] = Math.Min(max, 230f) + 14f;     // 7 pt padding each side
            }
            _natural = w;
            return w;
        }

        private static string KeyOf(PageSettings ps)
        {
            return ps.Bounds.Width + "x" + ps.Bounds.Height + "-" + ps.Margins.Left + "," + ps.Margins.Top + "," + ps.Margins.Right + "," + ps.Margins.Bottom;
        }

        private Layout BuildLayout(Graphics g, PageSettings ps)
        {
            var b = ps.Bounds;      // hundredths of an inch, already swapped when the page is landscape
            var m = ps.Margins;
            var L = new Layout
            {
                Key = KeyOf(ps),
                X = m.Left * PtPerUnit,
                Y = m.Top * PtPerUnit,
                W = (b.Width - m.Left - m.Right) * PtPerUnit,
                H = (b.Height - m.Top - m.Bottom) * PtPerUnit,
            };
            L.RowH = _cellF.GetHeight(g) + 7f;
            L.HdrH = _hdrF.GetHeight(g) + 10f;

            // Columns: natural widths, scaled so the table always fills the page width.
            var nat = Natural(g);
            float total = Math.Max(1f, nat.Sum());
            float scale = L.W / total;
            L.ColW = nat.Select(v => v * scale).ToArray();
            L.ColX = new float[nat.Length];
            float acc = 0f;
            for (int c = 0; c < nat.Length; c++) { L.ColX[c] = acc; acc += L.ColW[c]; }

            // First-page header block: brand, rule, title, two meta lines, summary box.
            float summaryTextH = g.MeasureString(_summary, _sumF, (int)Math.Max(50f, L.W - 20f)).Height;
            L.SummaryH = summaryTextH + 14f;
            L.FirstTop = _brandF.GetHeight(g) + 4f + 10f + _titleF.GetHeight(g) + 4f + (_metaF.GetHeight(g) + 2f) * 2f + 10f + L.SummaryH + 14f;
            L.ContTop = _titleF.GetHeight(g) + 4f + 10f + 10f;

            float usable = L.H - FooterHeight;
            L.RowsFirst = Math.Max(1, (int)Math.Floor((usable - L.FirstTop - L.HdrH) / L.RowH));
            L.RowsNext = Math.Max(1, (int)Math.Floor((usable - L.ContTop - L.HdrH) / L.RowH));
            L.Pages = _rows.Length <= L.RowsFirst ? 1 : 1 + (int)Math.Ceiling((_rows.Length - L.RowsFirst) / (double)L.RowsNext);
            return L;
        }

        // ---- drawing ------------------------------------------------------------------------
        private void OnPrintPage(object sender, PrintPageEventArgs e)
        {
            var g = e.Graphics;

            // Work in points. Keep the printer's origin offset (converted from 1/100 inch to points).
            float ox, oy;
            using (var t = g.Transform) { ox = t.OffsetX; oy = t.OffsetY; }
            g.ResetTransform();
            g.PageUnit = GraphicsUnit.Point;
            g.TranslateTransform(ox * PtPerUnit, oy * PtPerUnit);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;

            if (_layout == null || _layout.Key != KeyOf(e.PageSettings))
            {
                _layout = BuildLayout(g, e.PageSettings);
                _lastPages = _layout.Pages;
            }
            var L = _layout;
            _page++;

            int start = _page == 1 ? 0 : L.RowsFirst + (_page - 2) * L.RowsNext;
            int count = _page == 1 ? L.RowsFirst : L.RowsNext;
            int end = Math.Min(_rows.Length, start + count);

            float y = _page == 1 ? DrawFirstHeader(g, L) : DrawContinuedHeader(g, L);
            y = DrawTableHeader(g, L, y);

            if (_rows.Length == 0)
            {
                using (var br = new SolidBrush(Color.FromArgb(110, 110, 110)))
                using (var fmt = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                    g.DrawString("No records in this period.", _emptyF, br, new RectangleF(L.X, y, L.W, 60f), fmt);
            }
            for (int r = start; r < end; r++) y = DrawRow(g, L, y, r);
            if (end > start)
                using (var pen = new Pen(Color.FromArgb(60, 60, 60), 1f))
                    g.DrawLine(pen, L.X, y, L.X + L.W, y);

            DrawFooter(g, L, _page, L.Pages);
            e.HasMorePages = _page < L.Pages;
        }

        private float DrawFirstHeader(Graphics g, Layout L)
        {
            float y = L.Y;
            using (var orange = new SolidBrush(Brand))
            using (var gray = new SolidBrush(Color.FromArgb(110, 110, 110)))
            using (var dark = new SolidBrush(Color.FromArgb(70, 70, 70)))
            using (var black = new SolidBrush(Color.Black))
            using (var rule = new Pen(Brand, 2f))
            using (var boxFill = new SolidBrush(Color.FromArgb(246, 246, 246)))
            using (var boxPen = new Pen(Color.FromArgb(214, 214, 214), 1f))
            {
                g.DrawString("GYMORA", _brandF, orange, L.X, y);
                const string tag = "Gym Membership Management System";
                SizeF ts = g.MeasureString(tag, _subF);
                g.DrawString(tag, _subF, gray, L.X + L.W - ts.Width, y + _brandF.GetHeight(g) - ts.Height - 2f);
                y += _brandF.GetHeight(g) + 4f;
                g.DrawLine(rule, L.X, y, L.X + L.W, y);
                y += 10f;

                g.DrawString(_title, _titleF, black, L.X, y);
                y += _titleF.GetHeight(g) + 4f;
                g.DrawString("Period: " + _period, _metaF, dark, L.X, y);
                y += _metaF.GetHeight(g) + 2f;
                g.DrawString("Prepared by: " + _preparedBy + "     Printed: " + _printed, _metaF, gray, L.X, y);
                y += _metaF.GetHeight(g) + 2f + 10f;

                g.FillRectangle(boxFill, L.X, y, L.W, L.SummaryH);
                g.DrawRectangle(boxPen, L.X, y, L.W, L.SummaryH);
                g.DrawString(_summary, _sumF, black, new RectangleF(L.X + 10f, y + 7f, L.W - 20f, L.SummaryH - 8f));
                y += L.SummaryH + 14f;
            }
            return y;
        }

        private float DrawContinuedHeader(Graphics g, Layout L)
        {
            float y = L.Y;
            using (var orange = new SolidBrush(Brand))
            using (var gray = new SolidBrush(Color.FromArgb(110, 110, 110)))
            using (var rule = new Pen(Brand, 1.5f))
            using (var small = new Font("Segoe UI", 11f, FontStyle.Bold, GraphicsUnit.Point))
            {
                g.DrawString("GYMORA", small, orange, L.X, y);
                string t = _title + " (continued)";
                SizeF ts = g.MeasureString(t, _subF);
                g.DrawString(t, _subF, gray, L.X + L.W - ts.Width, y + 3f);
                y += _titleF.GetHeight(g) + 4f;
                g.DrawLine(rule, L.X, y, L.X + L.W, y);
                y += 10f;
            }
            return y + 10f;
        }

        private float DrawTableHeader(Graphics g, Layout L, float y)
        {
            using (var fill = new SolidBrush(Color.FromArgb(232, 232, 232)))
            using (var text = new SolidBrush(Color.Black))
            using (var pen = new Pen(Color.FromArgb(60, 60, 60), 1f))
            {
                g.FillRectangle(fill, L.X, y, L.W, L.HdrH);
                g.DrawLine(pen, L.X, y, L.X + L.W, y);
                for (int c = 0; c < _headers.Length; c++)
                    DrawCell(g, _headers[c], _hdrF, text, L, c, y, L.HdrH);
                g.DrawLine(pen, L.X, y + L.HdrH, L.X + L.W, y + L.HdrH);
            }
            return y + L.HdrH;
        }

        private float DrawRow(Graphics g, Layout L, float y, int r)
        {
            using (var zebra = new SolidBrush(Color.FromArgb(248, 248, 248)))
            using (var text = new SolidBrush(Color.FromArgb(25, 25, 25)))
            using (var line = new Pen(Color.FromArgb(225, 225, 225), 0.75f))
            {
                if (r % 2 == 1) g.FillRectangle(zebra, L.X, y, L.W, L.RowH);
                for (int c = 0; c < _headers.Length; c++)
                    DrawCell(g, _rows[r][c], _cellF, text, L, c, y, L.RowH);
                g.DrawLine(line, L.X, y + L.RowH, L.X + L.W, y + L.RowH);
            }
            return y + L.RowH;
        }

        private void DrawCell(Graphics g, string text, Font font, Brush brush, Layout L, int c, float y, float h)
        {
            using (var fmt = new StringFormat
            {
                Alignment = _right[c] ? StringAlignment.Far : StringAlignment.Near,
                LineAlignment = StringAlignment.Center,
                Trimming = StringTrimming.EllipsisCharacter,
                FormatFlags = StringFormatFlags.NoWrap,
            })
            {
                var rect = new RectangleF(L.X + L.ColX[c] + 6f, y, Math.Max(1f, L.ColW[c] - 12f), h);
                g.DrawString(text ?? "", font, brush, rect, fmt);
            }
        }

        private void DrawFooter(Graphics g, Layout L, int page, int pages)
        {
            float y = L.Y + L.H - FooterHeight + 6f;
            using (var gray = new SolidBrush(Color.FromArgb(110, 110, 110)))
            using (var pen = new Pen(Color.FromArgb(200, 200, 200), 0.75f))
            using (var right = new StringFormat { Alignment = StringAlignment.Far })
            {
                g.DrawLine(pen, L.X, y, L.X + L.W, y);
                g.DrawString("GYMORA  |  " + _title + "  |  Printed " + _printed, _footF, gray, L.X, y + 4f);
                g.DrawString("Page " + page + " of " + pages, _footF, gray, new RectangleF(L.X, y + 4f, L.W, 14f), right);
            }
        }

        public void Dispose()
        {
            _doc.Dispose();
            foreach (var f in new[] { _brandF, _subF, _titleF, _metaF, _sumF, _hdrF, _cellF, _footF, _emptyF }) f.Dispose();
        }
    }
}
