using System.Collections.Generic;

namespace CurrencyConverter
{
    public interface IRatesRepository
    {
        // يقرأ كل ملفات مجلد Data
        List<DailyRates> LoadAll();

        // يقرأ ملف واحد ويتحقق منه (يرمي FormatException برسالة مفهومة)
        DailyRates LoadFile(string path);
    }
}
