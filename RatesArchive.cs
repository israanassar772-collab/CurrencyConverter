using System;
using System.Collections.Generic;
using System.Linq;

namespace CurrencyConverter
{
    // أرشيف الأسعار: كل يوم له مفتاح (التاريخ) ومرتب زمنياً تلقائياً
    public class RatesArchive
    {
        private readonly SortedList<DateTime, DailyRates> _days =
            new SortedList<DateTime, DailyRates>();

        public int Count
        {
            get { return _days.Count; }
        }

        public IList<DateTime> Dates
        {
            get { return _days.Keys; }
        }

        // آخر يوم متوفر (أو null إذا الأرشيف فاضي)
        public DailyRates Latest
        {
            get
            {
                if (_days.Count == 0)
                    return null;
                return _days.Values[_days.Count - 1];
            }
        }

        public DailyRates Get(DateTime date)
        {
            DailyRates day;
            if (_days.TryGetValue(date.Date, out day))
                return day;
            return null;
        }

        // يرجع true إذا اليوم جديد، وfalse إذا استبدل يوم موجود
        public bool AddOrReplace(DailyRates day)
        {
            DateTime key = day.Date.Date;
            bool isNew = !_days.ContainsKey(key);
            _days[key] = day;
            return isNew;
        }

        public List<DailyRates> All()
        {
            return _days.Values.ToList();
        }

        public List<DailyRates> Between(DateTime from, DateTime to)
        {
            return _days.Values
                .Where(d => d.Date.Date >= from.Date && d.Date.Date <= to.Date)
                .ToList();
        }
    }
}
