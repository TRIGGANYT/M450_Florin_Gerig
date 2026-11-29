namespace BankkontoLib;

public class Bankkonto
{
    public decimal Guthaben { get; private set; }
    private static int naechsteNummer = 1;
    public int KontoNummer { get; }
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