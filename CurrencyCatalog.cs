using System.Collections.Generic;

namespace CurrencyConverter
{
    // أسماء العملات بالعربي (الملفات فيها الرموز فقط)
    public static class CurrencyCatalog
    {
        private static readonly Dictionary<string, string> _names =
            new Dictionary<string, string>
            {
                { "USD", "دولار أمريكي" },
                { "ILS", "شيكل" },
                { "JOD", "دينار أردني" },
                { "EGP", "جنيه مصري" },
                { "SAR", "ريال سعودي" },
                { "AED", "درهم إماراتي" },
                { "KWD", "دينار كويتي" },
                { "QAR", "ريال قطري" },
                { "BHD", "دينار بحريني" },
                { "OMR", "ريال عماني" },
                { "TRY", "ليرة تركية" }
            };

        public static string NameOf(string code)
        {
            string name;
            if (_names.TryGetValue(code, out name))
                return name;

            // عملة غير معروفة (من ملف مستورد): نعرض الرمز نفسه
            return code;
        }
    }
}
