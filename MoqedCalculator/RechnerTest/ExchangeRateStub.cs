using MoqedCalculator;

namespace RechnerTest
{
    internal sealed class ExchangeRateStub : IExchangeRateProvider
    {
        public double GetRate(Currency dst, Currency per)
        {
            return 2d;
        }
    }
}
