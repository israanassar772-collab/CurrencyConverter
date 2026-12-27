using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Web.Script.Serialization;

namespace CurrencyConverter
{
    public class RatesRepository : IRatesRepository
    {
        private readonly string _folder;

        public RatesRepository()
        {
            _folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
        }

        public List<DailyRates> LoadAll()
        {
            if (!Directory.Exists(_folder))
                throw new DirectoryNotFoundException("مجلد الأسعار (Data) غير موجود بجانب البرنامج");

            List<DailyRates> list = new List<DailyRates>();

            foreach (string file in Directory.GetFiles(_folder, "*.json"))
                list.Add(LoadFile(file));

            list.Sort((a, b) => a.Date.CompareTo(b.Date));
            return list;
        }

        public DailyRates LoadFile(string path)
        {
            string name = Path.GetFileName(path);
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            Dictionary<string, object> raw;

            try
            {
                raw = serializer.Deserialize<Dictionary<string, object>>(File.ReadAllText(path));
            }
            catch (ArgumentException)
            {
                throw new FormatException("الملف " + name + " ليس ملف JSON صالحاً");
            }
            catch (InvalidOperationException)
            {
                throw new FormatException("الملف " + name + " ليس ملف JSON صالحاً");
            }

            if (raw == null || !raw.ContainsKey("date") || !raw.ContainsKey("rates"))
                throw new FormatException("الملف " + name + " ينقصه الحقل date أو rates");

            // التاريخ لازم يكون بصيغة yyyy-MM-dd
            DateTime date;
            if (!DateTime.TryParseExact(Convert.ToString(raw["date"]), "yyyy-MM-dd",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
                throw new FormatException("التاريخ غير صالح في الملف " + name);

            DailyRates day = new DailyRates();
            day.Date = date;
            day.BaseCurrency = raw.ContainsKey("base") ? Convert.ToString(raw["base"]) : "USD";

            if (day.BaseCurrency != "USD")
                throw new FormatException("العملة المرجعية لازم تكون USD في الملف " + name);

            Dictionary<string, object> rates = raw["rates"] as Dictionary<string, object>;
            if (rates == null || rates.Count == 0)
                throw new FormatException("لا توجد أسعار في الملف " + name);

            foreach (KeyValuePair<string, object> item in rates)
            {
                decimal value;
                try
                {
                    value = Convert.ToDecimal(item.Value, CultureInfo.InvariantCulture);
                }
                catch (Exception)
                {
                    throw new FormatException("سعر غير صالح للعملة " + item.Key + " في الملف " + name);
                }

                if (value <= 0)
                    throw new FormatException("السعر لازم يكون موجباً (" + item.Key + ") في الملف " + name);

                day.Rates[item.Key] = value;
            }

            // الدولار لازم يكون موجود وسعره 1
            decimal usd;
            if (!day.Rates.TryGetValue("USD", out usd) || usd != 1m)
                throw new FormatException("سعر USD لازم يكون 1 في الملف " + name);

            return day;
        }
    }
}
