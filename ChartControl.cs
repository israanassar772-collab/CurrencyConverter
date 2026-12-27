using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace CurrencyConverter
{
    public partial class ChartControl : UserControl
    {
        public ChartControl()
        {
            InitializeComponent();
            btnShow.Click += btnShow_Click;

            SetupChart();
            LoadInputs();
            ShowChart(false);   // نرسم أول مرة بدون رسائل
        }

        // إعدادات الرسم الثابتة (العناوين والمحاور)
        private void SetupChart()
        {
            chartRates.Legends.Clear();
            ChartArea area = chartRates.ChartAreas[0];
            area.AxisX.Title = "التاريخ";
            area.AxisY.Title = "عدد الوحدات لكل دولار";
            area.AxisX.MajorGrid.LineColor = System.Drawing.Color.Gainsboro;
            area.AxisY.MajorGrid.LineColor = System.Drawing.Color.Gainsboro;
        }

        // يعبّي القائمة والتواريخ من أرشيف الأسعار
        private void LoadInputs()
        {
            try
            {
                RatesArchive archive = AppSession.Archive;
                if (archive.Count == 0)
                {
                    MessageBox.Show("لا توجد أسعار متاحة");
                    return;
                }

                // كل العملات ما عدا الدولار (لأن سعره دائماً 1)
                foreach (string code in archive.Latest.Rates.Keys)
                    if (code != "USD")
                        cmbCurrency.Items.Add(code);

                cmbCurrency.SelectedItem = cmbCurrency.Items.Contains("ILS") ? "ILS" : cmbCurrency.Items[0];

                dtpFrom.Value = archive.Dates[0];
                dtpTo.Value = archive.Dates[archive.Count - 1];
            }
            catch (Exception ex)
            {
                MessageBox.Show("تعذر تحميل البيانات: " + ex.Message);
            }
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            ShowChart(true);
        }

        private void ShowChart(bool showMessage)
        {
            if (cmbCurrency.SelectedItem == null) return;

            DateTime from = dtpFrom.Value.Date;
            DateTime to = dtpTo.Value.Date;

            if (from > to)
            {
                if (showMessage)
                    MessageBox.Show("تاريخ البداية يجب أن يكون قبل تاريخ النهاية أو يساويه");
                return;
            }

            try
            {
                string code = cmbCurrency.SelectedItem.ToString();
                List<DailyRates> days = AppSession.Archive.Between(from, to);

                Series series = new Series(code);
                series.ChartType = SeriesChartType.Line;
                series.BorderWidth = 3;
                series.MarkerStyle = MarkerStyle.Circle;
                series.MarkerSize = 8;
                series.IsValueShownAsLabel = true;
                series.LabelFormat = "0.0000";

                List<decimal> values = new List<decimal>();

                // نضيف فقط الأيام الموجودة فعلاً (ما نخترع أيام ناقصة)
                foreach (DailyRates day in days)
                {
                    decimal rate;
                    if (day.Rates.TryGetValue(code, out rate))
                    {
                        series.Points.AddXY(day.Date.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture), (double)rate);
                        values.Add(rate);
                    }
                }

                chartRates.Series.Clear();

                if (values.Count == 0)
                {
                    lblStats.Text = "لا توجد بيانات في هذه الفترة";
                    if (showMessage)
                        MessageBox.Show("لا توجد بيانات لهذه العملة في الفترة المختارة");
                    return;
                }

                chartRates.Series.Add(series);

                decimal min = values.Min();
                decimal max = values.Max();
                decimal avg = values.Average();

                chartRates.ChartAreas[0].AxisY.Minimum = (double)(min * 0.99m);
                chartRates.ChartAreas[0].AxisY.Maximum = (double)(max * 1.01m);

                lblStats.Text = "عدد الأيام: " + values.Count.ToString(CultureInfo.InvariantCulture)
                    + "   |   أقل سعر: " + min.ToString("0.0000", CultureInfo.InvariantCulture)
                    + "   |   أعلى سعر: " + max.ToString("0.0000", CultureInfo.InvariantCulture)
                    + "   |   المتوسط: " + avg.ToString("0.0000", CultureInfo.InvariantCulture);
            }
            catch (Exception ex)
            {
                MessageBox.Show("تعذر رسم البيانات: " + ex.Message);
            }
        }
    }
}
