namespace BankkontoLib;

public class Bankkonto
{
    public decimal Guthaben { get; private set; }
    private static int naechsteNummer = 1;
    public int KontoNummer { get; }
    public static decimal PassivZins { get; set; } = 1m;
    public static decimal AktivZins { get; set; } = 5m;
    public Bankkonto()
    {
        KontoNummer = naechsteNummer;
        naechsteNummer++;
    }
    public void ZahleEin(decimal betrag)
    {
        Guthaben += betrag;
    }
    public void Beziehe(decimal betrag)
    {
        Guthaben -= betrag;
    }
    public void Transferiere(Bankkonto konto, decimal betrag)
    {
        Beziehe(betrag);
        konto.ZahleEin(betrag);
    }
}