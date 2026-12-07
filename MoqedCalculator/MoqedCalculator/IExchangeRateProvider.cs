namespace MoqedCalculator
{
    public enum Currency
    {
        UNKNOWN = 0,
        CHF,
        USD,
    }

    // Der Calculator erhält einen IExchangeRateProvider über den Konstruktor.
    // GetRate(dst, per) liefert Einheiten der Zielwährung pro Einheit der Ausgangswährung.
    // Für USD nach CHF wird der Betrag mit GetRate(Currency.CHF, Currency.USD) multipliziert.
    // Für CHF nach USD werden die beiden Währungen vertauscht.
    // Ein Provider kann die Kurse von einem Wechselkursdienst beziehen und fehlende oder
    // ungültige Kurse als Fehler melden. Im Unit-Test liefert ein Mock feste Kurse.
    public interface IExchangeRateProvider
    {
        double GetRate(Currency dst, Currency per);
    }
}