namespace CurrencyConverter
{
    public class CurrencyCalculator
    {
        public virtual decimal Convert(decimal amount, decimal rateFrom, decimal rateTo)
        {
            return amount * rateTo / rateFrom;
        }
    }

    public class RoundedCalculator : CurrencyCalculator
    {
        public override decimal Convert(decimal amount, decimal rateFrom, decimal rateTo)
        {
            return System.Math.Round(base.Convert(amount, rateFrom, rateTo), 4);
        }
    }
}