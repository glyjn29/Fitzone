using FitZoneGym.Services;

namespace FitZoneGym.Forms
{
    public partial class WalkInPaymentForm : Form
    {
        private readonly int _visitId;
        private bool _busy;
        private readonly InputGuard _guard;

        public WalkInPaymentForm()
        {
            InitializeComponent();
            cboMethod.SelectedIndex = 0;
            if (Ui.IsDesignTime) return;

            _guard = new InputGuard(this)
                .Required(cboMethod, "Payment method")
                .Reference(txtRef, "Reference number", false)
                .RequiredWhen(txtRef, "Reference number", () => Convert.ToString(cboMethod.SelectedItem) != "Cash" && Services.Settings.GetBool("RequireReferenceForNonCash", true));
        }

        public WalkInPaymentForm(int visitId, string clientName, WalkInBill bill) : this()
        {
            _visitId = visitId;
            lblClient.Text = clientName;
            lblTime.Text = (int)bill.Elapsed.TotalHours + "h " + bill.Elapsed.Minutes + "m  ->  " + bill.Hours + " hr x " + Ui.Money(bill.Rate) + " per hour";
            lblAmount.Text = "Amount due: " + Ui.Money(bill.Amount);
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            if (_busy) return;
            if (!_guard.Validate()) return;
            _busy = true;
            btnConfirm.Enabled = false;
            try
            {
                string method = Convert.ToString(cboMethod.SelectedItem);
                if (!Ui.Run(() => WalkInService.CheckOut(_visitId, method, txtRef.Text))) return;
                DialogResult = DialogResult.OK;
            }
            finally
            {
                _busy = false;
                btnConfirm.Enabled = true;
            }
        }
    }
}
