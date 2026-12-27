namespace CurrencyConverter
{
    partial class ConvertControl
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblDate = new System.Windows.Forms.Label();
            this.lblFromCap = new System.Windows.Forms.Label();
            this.cmbFrom = new System.Windows.Forms.ComboBox();
            this.btnSwap = new System.Windows.Forms.Button();
            this.lblToCap = new System.Windows.Forms.Label();
            this.cmbTo = new System.Windows.Forms.ComboBox();
            this.lblAmountCap = new System.Windows.Forms.Label();
            this.txtAmount = new System.Windows.Forms.TextBox();
            this.lblResultCap = new System.Windows.Forms.Label();
            this.txtResult = new System.Windows.Forms.TextBox();
            this.lblRate = new System.Windows.Forms.Label();
            this.btnConvert = new System.Windows.Forms.Button();
            this.btnFavorite = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.DarkGoldenrod;
            this.lblTitle.Location = new System.Drawing.Point(30, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(440, 35);
            this.lblTitle.Text = "تحويل العملات";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblDate
            // 
            this.lblDate.ForeColor = System.Drawing.Color.DimGray;
            this.lblDate.Location = new System.Drawing.Point(30, 55);
            this.lblDate.Name = "lblDate";
            this.lblDate.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblDate.Size = new System.Drawing.Size(440, 20);
            this.lblDate.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblFromCap
            // 
            this.lblFromCap.Location = new System.Drawing.Point(30, 90);
            this.lblFromCap.Name = "lblFromCap";
            this.lblFromCap.Size = new System.Drawing.Size(440, 20);
            this.lblFromCap.Text = "من عملة";
            this.lblFromCap.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cmbFrom
            // 
            this.cmbFrom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFrom.Location = new System.Drawing.Point(30, 112);
            this.cmbFrom.Name = "cmbFrom";
            this.cmbFrom.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.cmbFrom.Size = new System.Drawing.Size(440, 21);
            // 
            // btnSwap
            // 
            this.btnSwap.Location = new System.Drawing.Point(30, 145);
            this.btnSwap.Name = "btnSwap";
            this.btnSwap.Size = new System.Drawing.Size(440, 30);
            this.btnSwap.Text = "تبديل العملات ⇅";
            this.btnSwap.UseVisualStyleBackColor = true;
            // 
            // lblToCap
            // 
            this.lblToCap.Location = new System.Drawing.Point(30, 185);
            this.lblToCap.Name = "lblToCap";
            this.lblToCap.Size = new System.Drawing.Size(440, 20);
            this.lblToCap.Text = "إلى عملة";
            this.lblToCap.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cmbTo
            // 
            this.cmbTo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTo.Location = new System.Drawing.Point(30, 207);
            this.cmbTo.Name = "cmbTo";
            this.cmbTo.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.cmbTo.Size = new System.Drawing.Size(440, 21);
            // 
            // lblAmountCap
            // 
            this.lblAmountCap.Location = new System.Drawing.Point(30, 240);
            this.lblAmountCap.Name = "lblAmountCap";
            this.lblAmountCap.Size = new System.Drawing.Size(440, 20);
            this.lblAmountCap.Text = "المبلغ";
            this.lblAmountCap.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtAmount
            // 
            this.txtAmount.Location = new System.Drawing.Point(30, 262);
            this.txtAmount.Name = "txtAmount";
            this.txtAmount.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtAmount.Size = new System.Drawing.Size(440, 20);
            // 
            // lblResultCap
            // 
            this.lblResultCap.Location = new System.Drawing.Point(30, 294);
            this.lblResultCap.Name = "lblResultCap";
            this.lblResultCap.Size = new System.Drawing.Size(440, 20);
            this.lblResultCap.Text = "المبلغ بعد التحويل";
            this.lblResultCap.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtResult
            // 
            this.txtResult.BackColor = System.Drawing.Color.White;
            this.txtResult.Location = new System.Drawing.Point(30, 316);
            this.txtResult.Name = "txtResult";
            this.txtResult.ReadOnly = true;
            this.txtResult.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtResult.Size = new System.Drawing.Size(440, 20);
            // 
            // lblRate
            // 
            this.lblRate.ForeColor = System.Drawing.Color.DimGray;
            this.lblRate.Location = new System.Drawing.Point(30, 345);
            this.lblRate.Name = "lblRate";
            this.lblRate.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblRate.Size = new System.Drawing.Size(440, 20);
            this.lblRate.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnConvert
            // 
            this.btnConvert.Location = new System.Drawing.Point(255, 378);
            this.btnConvert.Name = "btnConvert";
            this.btnConvert.Size = new System.Drawing.Size(215, 36);
            this.btnConvert.Text = "تحويل";
            this.btnConvert.UseVisualStyleBackColor = true;
            // 
            // btnFavorite
            // 
            this.btnFavorite.Location = new System.Drawing.Point(30, 378);
            this.btnFavorite.Name = "btnFavorite";
            this.btnFavorite.Size = new System.Drawing.Size(215, 36);
            this.btnFavorite.Text = "إضافة للمفضلة";
            this.btnFavorite.UseVisualStyleBackColor = true;
            // 
            // ConvertControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btnFavorite);
            this.Controls.Add(this.btnConvert);
            this.Controls.Add(this.lblRate);
            this.Controls.Add(this.txtResult);
            this.Controls.Add(this.lblResultCap);
            this.Controls.Add(this.txtAmount);
            this.Controls.Add(this.lblAmountCap);
            this.Controls.Add(this.cmbTo);
            this.Controls.Add(this.lblToCap);
            this.Controls.Add(this.btnSwap);
            this.Controls.Add(this.cmbFrom);
            this.Controls.Add(this.lblFromCap);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.lblTitle);
            this.Name = "ConvertControl";
            this.Size = new System.Drawing.Size(500, 440);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Label lblFromCap;
        private System.Windows.Forms.ComboBox cmbFrom;
        private System.Windows.Forms.Button btnSwap;
        private System.Windows.Forms.Label lblToCap;
        private System.Windows.Forms.ComboBox cmbTo;
        private System.Windows.Forms.Label lblAmountCap;
        private System.Windows.Forms.TextBox txtAmount;
        private System.Windows.Forms.Label lblResultCap;
        private System.Windows.Forms.TextBox txtResult;
        private System.Windows.Forms.Label lblRate;
        private System.Windows.Forms.Button btnConvert;
        private System.Windows.Forms.Button btnFavorite;
    }
}
