using FitZoneGym.Services;

namespace FitZoneGym.Forms
{
    public partial class ReportsForm : ShellForm
    {
        protected override string NavKey { get { return "reports"; } }

        public ReportsForm()
        {
            InitializeComponent();
            cboType.SelectedIndex = 0;
            dtpFrom.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dtpTo.Value = DateTime.Today;
            Ui.StyleGrid(dgvReport);
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            Ui.Run(() =>
            {
                var r = ReportService.Generate((string)cboType.SelectedItem, dtpFrom.Value.Date, dtpTo.Value.Date);
                string[] dates = { "Date", "Start", "Expiration", "Previous Expiry", "New Expiry", "Requested", "From", "To" };
                string[] money = { "Amount", "Charged", "Paid", "Balance", "Total Due", "Fee", "Prorated", "Discount", "Fees", "Total", "Rate" };
                Ui.Bind(dgvReport, r.Data, null, money, dates);
                lblSummary.Text = r.Summary + (r.Data.Rows.Count == 0 ? "   (no records in this period)" : "");
                _title = (string)cboType.SelectedItem;
                _summary = lblSummary.Text;
                _period = dtpFrom.Value.Date.ToString("MMM d, yyyy") + " - " + dtpTo.Value.Date.ToString("MMM d, yyyy");
                btnPreview.Enabled = btnPrint.Enabled = true;
            });
        }

        private string _title = "", _period = "", _summary = "";

        private ReportPrinter BuildPrinter()
        {
            return ReportPrinter.FromGrid(dgvReport, _title, _period, _summary, Session.Current == null ? "" : Session.Current.FullName);
        }

        // Opens the white-paper preview (what you see is what the printer prints).
        private void btnPreview_Click(object sender, EventArgs e)
        {
            Ui.Run(() =>
            {
                using (var printer = BuildPrinter())
                using (var f = new ReportPreviewForm(printer))
                    f.ShowDialog(this);
            });
        }

        // Prints straight away through the Windows print dialog.
        private void btnPrint_Click(object sender, EventArgs e)
        {
            Ui.Run(() => { using (var printer = BuildPrinter()) printer.PrintWithDialog(this); });
        }
    }
}
