using System.Drawing.Printing;

namespace FitZoneGym
{
    /// <summary>Shows the report on a white sheet of paper, exactly as it will come out of the printer.</summary>
    public partial class ReportPreviewForm : Form
    {
        private readonly ReportPrinter _printer;
        private bool _ready;

        public ReportPreviewForm() { InitializeComponent(); }

        public ReportPreviewForm(ReportPrinter printer) : this()
        {
            _printer = printer;
            if (Ui.IsDesignTime) return;
            Text = "Print Preview - " + printer.Title;
            preview.Document = printer.Document;
            cboOrient.SelectedIndex = 0;
            cboZoom.SelectedIndex = 0;
            _ready = true;
            Theme.Apply(this);
            UpdatePager();
        }

        protected override void OnShown(EventArgs e) { base.OnShown(e); UpdatePager(); }

        private void UpdatePager()
        {
            if (_printer == null) return;
            int pages = _printer.PageCount;
            int cur = Math.Min(preview.StartPage + 1, pages);
            lblPage.Text = "Page " + cur + " of " + pages;
            btnPrev.Enabled = cur > 1;
            btnNext.Enabled = cur < pages;
        }

        private void Refresh_()
        {
            if (!_ready) return;
            preview.InvalidatePreview();
            if (preview.StartPage >= _printer.PageCount) preview.StartPage = 0;
            UpdatePager();
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            Ui.Run(() => { if (_printer.PrintWithDialog(this)) Close(); });
        }

        private void btnSetup_Click(object sender, EventArgs e)
        {
            Ui.Run(() => { if (_printer.PageSetup(this)) Refresh_(); });
        }

        private void cboOrient_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_ready) return;
            _printer.Orientation = cboOrient.SelectedIndex == 1 ? PaperOrientation.Portrait
                                 : cboOrient.SelectedIndex == 2 ? PaperOrientation.Landscape : PaperOrientation.Auto;
            Refresh_();
        }

        private void cboZoom_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_ready) return;
            if (cboZoom.SelectedIndex == 0) preview.AutoZoom = true;
            else
            {
                preview.AutoZoom = false;
                preview.Zoom = double.Parse(((string)cboZoom.SelectedItem).TrimEnd('%')) / 100.0;
            }
        }

        private void btnPrev_Click(object sender, EventArgs e) { if (preview.StartPage > 0) preview.StartPage--; }
        private void btnNext_Click(object sender, EventArgs e) { if (preview.StartPage + 1 < _printer.PageCount) preview.StartPage++; }
        private void preview_StartPageChanged(object sender, EventArgs e) { UpdatePager(); }
        private void btnClose_Click(object sender, EventArgs e) { Close(); }
    }
}
