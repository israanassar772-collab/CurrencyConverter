namespace CurrencyConverter
{
    // يحمل الأرشيف مرة واحدة ويشاركه بين كل الشاشات
    public static class AppSession
    {
        private static RatesArchive _archive;

        public static RatesArchive Archive
        {
            get
            {
                if (_archive == null)
                    _archive = Load();
                return _archive;
            }
        }

        private static RatesArchive Load()
        {
            IRatesRepository repo = new RatesRepository();
            RatesArchive archive = new RatesArchive();

            foreach (DailyRates day in repo.LoadAll())
                archive.AddOrReplace(day);

            return archive;
        }
    }
}
