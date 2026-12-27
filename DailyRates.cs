using System;
using System.Collections.Generic;

namespace CurrencyConverter
{
    public class DailyRates
    {
        public DateTime Date { get; set; }
        public string BaseCurrency { get; set; }
        public Dictionary<string, decimal> Rates { get; set; }

        public DailyRates()
        {
            Rates = new Dictionary<string, decimal>();
        }
    }
}