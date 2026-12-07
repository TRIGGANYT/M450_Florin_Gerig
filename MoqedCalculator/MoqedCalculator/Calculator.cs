using System.Runtime.InteropServices.Marshalling;

namespace MoqedCalculator
{
    public class Calculator : ICalculator
    {
        private const double Maximalwert = 1_000_000_000_000d;

        private readonly IExchangeRateProvider? exchangeRateProvider;
        private readonly IExpressionEvaluator? expressionEvaluator;

        public Calculator()
        {
        }

        public Calculator(IExchangeRateProvider exchangeRateProvider)
        {
            ArgumentNullException.ThrowIfNull(exchangeRateProvider);
            this.exchangeRateProvider = exchangeRateProvider;
        }
        
        public Calculator(IExchangeRateProvider exchangeRateProvider, IExpressionEvaluator expressionEvaluator)
            : this(exchangeRateProvider)
        {
            ArgumentNullException.ThrowIfNull(expressionEvaluator);
            this.expressionEvaluator = expressionEvaluator;
        }

        public void WertebereichUeberschritten(double left, double right)
        {
            PruefeOperand(left, nameof(left));
            PruefeOperand(right, nameof(right));
        }

        public double Add(double left, double right)
        {
            throw new NotImplementedException();
        }

        public double ConvertChfToUsd(double chf)
        {
            return ConvertCurrency(chf, Currency.USD, Currency.CHF);
        }

        public double ConvertUsdToChf(double usd)
        {
            return ConvertCurrency(usd, Currency.CHF, Currency.USD);
        }

        private double ConvertCurrency(double amount, Currency destination, Currency source)
        {
            var provider = exchangeRateProvider
                ?? throw new InvalidOperationException("Für die Währungsumrechnung fehlt ein Wechselkursanbieter.");
            return amount * provider.GetRate(destination, source);
        }

        public double Divide(double left, double right)
        {
            WertebereichUeberschritten(left, right);
            if (right == 0)
            {
                throw new DivideByZeroException();
            }

            double ergebnis = left / right;
            if (!LiegtImWertebereich(ergebnis))
            {
                throw new OverflowException("Das Ergebnis der Division liegt ausserhalb des Wertebereichs von -10^12 bis +10^12.");
            }

            return ergebnis;
        }

        public double Eval(string expression)
        {
            var evaluator = expressionEvaluator
                ?? throw new InvalidOperationException("Für die Auswertung fehlt ein Ausdrucksdienst.");
            if (!evaluator.ExpressionValidate(expression))
            {
                throw new InvalidArgumentException("Der Ausdruck kann nicht ausgewertet werden.", nameof(expression));
            }

            return evaluator.ExpressionEvaluate(expression);
        }

        public double Multiply(double left, double right)
        {
            throw new NotImplementedException();
        }

        public double Subtract(double left, double right)
        {
            throw new NotImplementedException();
        }

        // Der Aufrufer öffnet und schliesst die Datenquelle.
        public double CollectDataFrom(IDataService dataService)
        {
            ArgumentNullException.ThrowIfNull(dataService);
            if (!dataService.GetFirst(out int ersterWert))
            {
                return 0d;
            }

            double summe = ersterWert;
            while (dataService.GetNext(out int wert))
            {
                summe += wert;
            }

            return summe;
        }

        private static void PruefeOperand(double wert, string parameterName)
        {
            if (!LiegtImWertebereich(wert))
            {
                throw new ArgumentOutOfRangeException(parameterName, wert,
                    "Der Operand muss zwischen -10^12 und +10^12 liegen.");
            }
        }

        private static bool LiegtImWertebereich(double wert)
        {
            return wert >= -Maximalwert && wert <= Maximalwert;
        }
    }
}
