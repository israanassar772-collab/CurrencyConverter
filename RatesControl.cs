using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;

namespace CurrencyConverter
{
    public partial class RatesControl : UserControl
    {
        public RatesControl()
        {
            InitializeComponent();
            SetupGrid();
            cmbDates.SelectedIndexChanged += cmbDates_SelectedIndexChanged;
            LoadData();
        }

        // الجدول 3 أعمدة بس: الرمز، العملة، لكل دولار
        private void SetupGrid()
        {
            dgvRates.AutoGenerateColumns = false;
            dgvRates.Columns.Clear();
            dgvRates.Columns.Add("colCode", "الرمز");
            dgvRates.Columns.Add("colName", "العملة");
            dgvRates.Columns.Add("colRate", "لكل دولار");
            dgvRates.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }

        private void LoadData()
        {
            try
            {
                RefreshDates(null);
            }
            catch (Exception ex)
            {
                MessageBox.Show("تعذر تحميل الأسعار: " + ex.Message);
            }
        }

        // يعبي قائمة التواريخ من الأرشيف، ويختار التاريخ المطلوب (أو آخر يوم)
        private void RefreshDates(DateTime? keepDate)
        {
            RatesArchive archive = AppSession.Archive;

            cmbDates.Items.Clear();
            foreach (DateTime date in archive.Dates)
                cmbDates.Items.Add(date.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture));

            if (archive.Count == 0)
            {
                dgvRates.Rows.Clear();
                lblInfo.Text = "لا توجد أسعار متاحة";
                return;
            }

            int index = archive.Count - 1;
            if (keepDate.HasValue)
            {
                int found = archive.Dates.IndexOf(keepDate.Value.Date);
                if (found >= 0)
                    index = found;
            }

            cmbDates.SelectedIndex = index;
        }

        private void cmbDates_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbDates.SelectedIndex < 0)
                return;

            DateTime date = AppSession.Archive.Dates[cmbDates.SelectedIndex];
            DailyRates day = AppSession.Archive.Get(date);
            if (day == null)
            {
                dgvRates.Rows.Clear();
                lblInfo.Text = "لا توجد أسعار لهذا التاريخ";
                return;
            }

            dgvRates.Rows.Clear();
            foreach (KeyValuePair<string, decimal> item in day.Rates)
            {
                dgvRates.Rows.Add(
                    item.Key,
                    CurrencyCatalog.NameOf(item.Key),
                    item.Value.ToString("0.0000", CultureInfo.InvariantCulture));
            }

            lblInfo.Text = "عدد العملات: " + day.Rates.Count
                + "     |     تاريخ البيانات: "
                + day.Date.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture);
        }

        private void btnImport_Click(object sender, EventArgs e)
        {
            try
            {
                using (OpenFileDialog dialog = new OpenFileDialog())
                {
                    dialog.Title = "اختيار ملفات الأسعار";
                    dialog.Filter = "ملفات JSON (*.json)|*.json";
                    dialog.Multiselect = true;

                    if (dialog.ShowDialog() != DialogResult.OK)
                        return;

                    IRatesRepository repo = new RatesRepository();
                    int added = 0;
                    int replaced = 0;
                    DateTime? lastDate = null;
                    List<string> errors = new List<string>();

                    foreach (string file in dialog.FileNames)
                    {
                        try
                        {
                            DailyRates day = repo.LoadFile(file);
                            if (AppSession.Archive.AddOrReplace(day))
                                added++;
                            else
                                replaced++;
                            lastDate = day.Date;
                        }
                        catch (Exception ex)
                        {
                            errors.Add(ex.Message);
                        }
                    }

                    RefreshDates(lastDate);

                    string message = "ملفات جديدة: " + added + "   |   ملفات محدّثة: " + replaced;
                    if (errors.Count > 0)
                        message += "\n\nملفات فشل استيرادها:\n" + string.Join("\n", errors);

                    MessageBox.Show(message);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("تعذر استيراد الملفات: " + ex.Message);
            }
        }
    }
}
