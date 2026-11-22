namespace FitZoneGym
{
    partial class ReportPreviewForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            toolbar = new System.Windows.Forms.FlowLayoutPanel();
            btnPrint = new FitZoneGym.Controls.ThemedButton();
            btnSetup = new FitZoneGym.Controls.ThemedButton();
            lblOrient = new System.Windows.Forms.Label();
            cboOrient = new System.Windows.Forms.ComboBox();
            btnPrev = new FitZoneGym.Controls.ThemedButton();
            lblPage = new System.Windows.Forms.Label();
            btnNext = new FitZoneGym.Controls.ThemedButton();
            lblZoom = new System.Windows.Forms.Label();
            cboZoom = new System.Windows.Forms.ComboBox();
            btnClose = new FitZoneGym.Controls.ThemedButton();
            preview = new System.Windows.Forms.PrintPreviewControl();
            toolbar.SuspendLayout();
            SuspendLayout();

            toolbar.BackColor = System.Drawing.Color.FromArgb(35, 36, 47);
            toolbar.Dock = System.Windows.Forms.DockStyle.Top;
            toolbar.Height = 56;
            toolbar.Padding = new System.Windows.Forms.Padding(12, 8, 12, 4);
            toolbar.Name = "toolbar";
            toolbar.WrapContents = false;
            toolbar.AutoScroll = true;
            toolbar.Controls.Add(btnPrint);
            toolbar.Controls.Add(btnSetup);
            toolbar.Controls.Add(lblOrient);
            toolbar.Controls.Add(cboOrient);
            toolbar.Controls.Add(btnPrev);
            toolbar.Controls.Add(lblPage);
            toolbar.Controls.Add(btnNext);
            toolbar.Controls.Add(lblZoom);
            toolbar.Controls.Add(cboZoom);
            toolbar.Controls.Add(btnClose);

            btnPrint.Kind = FitZoneGym.Controls.ButtonKind.Primary;
            btnPrint.Name = "btnPrint"; btnPrint.Size = new System.Drawing.Size(110, 38); btnPrint.Text = "Print"; btnPrint.TabIndex = 0;
            btnPrint.Click += btnPrint_Click;
            btnSetup.Name = "btnSetup"; btnSetup.Size = new System.Drawing.Size(120, 38); btnSetup.Text = "Page Setup"; btnSetup.TabIndex = 1;
            btnSetup.Click += btnSetup_Click;

            lblOrient.AutoSize = true; lblOrient.Name = "lblOrient"; lblOrient.Text = "Paper";
            lblOrient.ForeColor = System.Drawing.Color.FromArgb(152, 155, 172);
            lblOrient.Margin = new System.Windows.Forms.Padding(14, 10, 4, 0);
            cboOrient.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cboOrient.Items.AddRange(new object[] { "Auto", "Portrait", "Landscape" });
            cboOrient.Name = "cboOrient"; cboOrient.Width = 110; cboOrient.TabIndex = 2;
            cboOrient.Margin = new System.Windows.Forms.Padding(0, 5, 8, 0);
            cboOrient.SelectedIndexChanged += cboOrient_SelectedIndexChanged;

            btnPrev.Name = "btnPrev"; btnPrev.Size = new System.Drawing.Size(40, 38); btnPrev.Text = "<"; btnPrev.TabIndex = 3;
            btnPrev.Margin = new System.Windows.Forms.Padding(10, 0, 0, 0);
            btnPrev.Click += btnPrev_Click;
            lblPage.AutoSize = false; lblPage.Name = "lblPage"; lblPage.Size = new System.Drawing.Size(100, 38);
            lblPage.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            lblPage.ForeColor = System.Drawing.Color.FromArgb(244, 244, 248);
            lblPage.Margin = new System.Windows.Forms.Padding(0);
            btnNext.Name = "btnNext"; btnNext.Size = new System.Drawing.Size(40, 38); btnNext.Text = ">"; btnNext.TabIndex = 4;
            btnNext.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            btnNext.Click += btnNext_Click;

            lblZoom.AutoSize = true; lblZoom.Name = "lblZoom"; lblZoom.Text = "Zoom";
            lblZoom.ForeColor = System.Drawing.Color.FromArgb(152, 155, 172);
            lblZoom.Margin = new System.Windows.Forms.Padding(10, 10, 4, 0);
            cboZoom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cboZoom.Items.AddRange(new object[] { "Fit page", "75%", "100%", "125%", "150%" });
            cboZoom.Name = "cboZoom"; cboZoom.Width = 100; cboZoom.TabIndex = 5;
            cboZoom.Margin = new System.Windows.Forms.Padding(0, 5, 8, 0);
            cboZoom.SelectedIndexChanged += cboZoom_SelectedIndexChanged;

            btnClose.Name = "btnClose"; btnClose.Size = new System.Drawing.Size(100, 38); btnClose.Text = "Close"; btnClose.TabIndex = 6;
            btnClose.Margin = new System.Windows.Forms.Padding(10, 0, 0, 0);
            btnClose.Click += btnClose_Click;

            // The "desk" behind the white paper
            preview.BackColor = System.Drawing.Color.FromArgb(70, 72, 86);
            preview.Dock = System.Windows.Forms.DockStyle.Fill;
            preview.Name = "preview";
            preview.Columns = 1;
            preview.AutoZoom = true;
            preview.UseAntiAlias = true;
            preview.StartPageChanged += preview_StartPageChanged;

            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(24, 25, 33);
            ClientSize = new System.Drawing.Size(1000, 720);
            Controls.Add(preview);
            Controls.Add(toolbar);
            MinimumSize = new System.Drawing.Size(760, 480);
            Name = "ReportPreviewForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Print Preview";
            toolbar.ResumeLayout(false);
            toolbar.PerformLayout();
            ResumeLayout(false);
        }

        private System.Windows.Forms.FlowLayoutPanel toolbar;
        private FitZoneGym.Controls.ThemedButton btnPrint;
        private FitZoneGym.Controls.ThemedButton btnSetup;
        private System.Windows.Forms.Label lblOrient;
        private System.Windows.Forms.ComboBox cboOrient;
        private FitZoneGym.Controls.ThemedButton btnPrev;
        private System.Windows.Forms.Label lblPage;
        private FitZoneGym.Controls.ThemedButton btnNext;
        private System.Windows.Forms.Label lblZoom;
        private System.Windows.Forms.ComboBox cboZoom;
        private FitZoneGym.Controls.ThemedButton btnClose;
        private System.Windows.Forms.PrintPreviewControl preview;
    }
}
