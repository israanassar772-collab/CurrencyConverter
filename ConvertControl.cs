using System;
using System.Globalization;
using System.Windows.Forms;

namespace CurrencyConverter
{
    public partial class ConvertControl : UserControl
    {
        private DailyRates _latest;
        private bool _ready = false;   // عشان ما يحسب أثناء تعبئة القوائم

        public ConvertControl()
        {
            InitializeComponent();

            btnConvert.Click += btnConvert_Click;
            btnSwap.Click += btnSwap_Click;
            btnFavorite.Click += btnFavorite_Click;
            txtAmount.TextChanged += InputsChanged;
            cmbFrom.SelectedIndexChanged += InputsChanged;
            cmbTo.SelectedIndexChanged += InputsChanged;

            LoadCurrencies();
            _ready = true;
            Recalculate(false);
        }

        // نفس الشاشة لكن مع زوج عملات جاهز (يستعملها زر "استخدام الزوج" في المفضلة)
        public ConvertControl(string from, string to) : this()
        {
            if (cmbFrom.Items.Contains(from)) cmbFrom.SelectedItem = from;
            if (cmbTo.Items.Contains(to)) cmbTo.SelectedItem = to;
        }

        private void LoadCurrencies()
        {
            try
            {
                _latest = AppSession.Archive.Latest;
                if (_latest == null)
                {
                    MessageBox.Show("لا توجد أسعار متاحة");
                    return;
                }

                foreach (string code in _latest.Rates.Keys)
                {
                    cmbFrom.Items.Add(code);
                    cmbTo.Items.Add(code);
                }

                cmbFrom.SelectedItem = cmbFrom.Items.Contains("USD") ? "USD" : cmbFrom.Items[0];
                cmbTo.SelectedItem = cmbTo.Items.Contains("ILS") ? "ILS" : cmbTo.Items[0];

                lblDate.Text = "أحدث تاريخ للأسعار: " +
                    _latest.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            }
            catch (Exception ex)
            {
                MessageBox.Show("تعذر تحميل العملات: " + ex.Message);
            }
        }

        // يقرأ المبلغ: لازم رقم وما يكون سالب
        private bool TryReadAmount(out decimal amount)
        {
            return decimal.TryParse(txtAmount.Text.Trim(), NumberStyles.Number,
                       CultureInfo.InvariantCulture, out amount) && amount >= 0;
        }

        // showMessage = true لما تضغطي زر "تحويل"، وfalse للتحديث التلقائي
        private void Recalculate(bool showMessage)
        {
            if (!_ready || _latest == null || cmbFrom.SelectedItem == null || cmbTo.SelectedItem == null)
                return;

            string from = cmbFrom.SelectedItem.ToString();
            string to = cmbTo.SelectedItem.ToString();

            try
            {
                decimal rateFrom = _latest.Rates[from];
                decimal rateTo = _latest.Rates[to];

                // سطر سعر الوحدة
                decimal unit = new CurrencyCalculator().Convert(1m, rateFrom, rateTo);
                lblRate.Text = "1 " + from + " = " +
                    unit.ToString("0.000000", CultureInfo.InvariantCulture) + " " + to;

                decimal amount;
                if (!TryReadAmount(out amount))
                {
                    txtResult.Text = "";
                    if (showMessage)
                        MessageBox.Show("أدخلي مبلغاً صحيحاً (رقم غير سالب)");
                    return;
                }

                CurrencyCalculator calc = new RoundedCalculator();
                decimal result = calc.Convert(amount, rateFrom, rateTo);
                txtResult.Text = result.ToString("0.0000", CultureInfo.InvariantCulture) + " " + to;
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء التحويل: " + ex.Message);
            }
        }

        private void InputsChanged(object sender, EventArgs e)
        {
            Recalculate(false);
        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            Recalculate(true);
        }

        // تبديل العملتين
        private void btnSwap_Click(object sender, EventArgs e)
        {
            if (cmbFrom.SelectedItem == null || cmbTo.SelectedItem == null) return;

            object from = cmbFrom.SelectedItem;
            object to = cmbTo.SelectedItem;

            _ready = false;               // نوقف الحساب لحد ما نبدّل الاثنتين
            cmbFrom.SelectedItem = to;
            cmbTo.SelectedItem = from;
            _ready = true;
            Recalculate(false);
        }

        private void btnFavorite_Click(object sender, EventArgs e)
        {
            if (cmbFrom.SelectedItem == null || cmbTo.SelectedItem == null) return;

            string from = cmbFrom.SelectedItem.ToString();
            string to = cmbTo.SelectedItem.ToString();

            if (from == to)
            {
                MessageBox.Show("اختاري عملتين مختلفتين");
                return;
            }

            if (FavoritesStore.Add(from, to))
                MessageBox.Show("تمت إضافة الزوج " + from + " ← " + to + " إلى المفضلة");
            else
                MessageBox.Show("هذا الزوج موجود مسبقاً في المفضلة");
        }
    }
}
