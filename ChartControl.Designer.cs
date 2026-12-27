namespace CurrencyConverter
{
    partial class ChartControl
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

        #region Component Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblFromCap = new System.Windows.Forms.Label();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.lblToCap = new System.Windows.Forms.Label();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.lblCurrencyCap = new System.Windows.Forms.Label();
            this.cmbCurrency = new System.Windows.Forms.ComboBox();
            this.btnShow = new System.Windows.Forms.Button();
            this.lblStats = new System.Windows.Forms.Label();
            this.chartRates = new System.Windows.Forms.DataVisualization.Charting.Chart();
            ((System.ComponentModel.ISupportInitialize)(this.chartRates)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.DarkGoldenrod;
            this.lblTitle.Location = new System.Drawing.Point(30, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(600, 35);
            this.lblTitle.Text = "التحليل التاريخي";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblFromCap
            // 
            this.lblFromCap.Location = new System.Drawing.Point(440, 60);
            this.lblFromCap.Name = "lblFromCap";
            this.lblFromCap.Size = new System.Drawing.Size(190, 20);
            this.lblFromCap.Text = "من تاريخ";
            this.lblFromCap.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // dtpFrom
            // 
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFrom.Location = new System.Drawing.Point(440, 82);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.dtpFrom.Size = new System.Drawing.Size(190, 20);
            // 
            // lblToCap
            // 
            this.lblToCap.Location = new System.Drawing.Point(235, 60);
            this.lblToCap.Name = "lblToCap";
            this.lblToCap.Size = new System.Drawing.Size(190, 20);
            this.lblToCap.Text = "إلى تاريخ";
            this.lblToCap.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // dtpTo
            // 
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTo.Location = new System.Drawing.Point(235, 82);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.dtpTo.Size = new System.Drawing.Size(190, 20);
            // 
            // lblCurrencyCap
            // 
            this.lblCurrencyCap.Location = new System.Drawing.Point(30, 60);
            this.lblCurrencyCap.Name = "lblCurrencyCap";
            this.lblCurrencyCap.Size = new System.Drawing.Size(190, 20);
            this.lblCurrencyCap.Text = "العملة";
            this.lblCurrencyCap.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cmbCurrency
            // 
            this.cmbCurrency.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCurrency.Location = new System.Drawing.Point(30, 82);
            this.cmbCurrency.Name = "cmbCurrency";
            this.cmbCurrency.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.cmbCurrency.Size = new System.Drawing.Size(190, 21);
            // 
            // btnShow
            // 
            this.btnShow.Location = new System.Drawing.Point(30, 115);
            this.btnShow.Name = "btnShow";
            this.btnShow.Size = new System.Drawing.Size(600, 32);
            this.btnShow.Text = "عرض الرسم";
            this.btnShow.UseVisualStyleBackColor = true;
            // 
            // lblStats
            // 
            this.lblStats.Location = new System.Drawing.Point(30, 155);
            this.lblStats.Name = "lblStats";
            this.lblStats.Size = new System.Drawing.Size(600, 22);
            this.lblStats.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // chartRates
            // 
            chartArea1.Name = "ChartArea1";
            this.chartRates.ChartAreas.Add(chartArea1);
            this.chartRates.Location = new System.Drawing.Point(30, 185);
            this.chartRates.Name = "chartRates";
            this.chartRates.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.chartRates.Size = new System.Drawing.Size(600, 285);
            // 
            // ChartControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.chartRates);
            this.Controls.Add(this.lblStats);
            this.Controls.Add(this.btnShow);
            this.Controls.Add(this.cmbCurrency);
            this.Controls.Add(this.lblCurrencyCap);
            this.Controls.Add(this.dtpTo);
            this.Controls.Add(this.lblToCap);
            this.Controls.Add(this.dtpFrom);
            this.Controls.Add(this.lblFromCap);
            this.Controls.Add(this.lblTitle);
            this.Name = "ChartControl";
            this.Size = new System.Drawing.Size(660, 490);
            ((System.ComponentModel.ISupportInitialize)(this.chartRates)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblFromCap;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label lblToCap;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.Label lblCurrencyCap;
        private System.Windows.Forms.ComboBox cmbCurrency;
        private System.Windows.Forms.Button btnShow;
        private System.Windows.Forms.Label lblStats;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartRates;
    }
}
