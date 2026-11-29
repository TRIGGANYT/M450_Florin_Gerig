namespace BankkontoLib;

public abstract class Bankkonto : IKonto
{
    public decimal Guthaben { get; private set; }
    private static int naechsteNummer = 1;
    public int KontoNummer { get; }
    public static decimal PassivZins { get; set; } = 1m;
    public static decimal AktivZins { get; set; } = 5m;
    private decimal aufgelaufeneZinsen = 0m;
    public virtual decimal Habenzins => PassivZins;
    public virtual decimal Jahresgebuehr => 0m;
    public Kontostatus Status { get; set; } = Kontostatus.Standard;
    public Bankkonto()
    {
        KontoNummer = naechsteNummer;
        naechsteNummer++;
    }
    public void ZahleEin(decimal betrag)
    {
        Guthaben += betrag;
    }
    public virtual void Beziehe(decimal betrag)
    {
        Guthaben -= betrag;
    }
    public void Transferiere(Bankkonto konto, decimal betrag)
    {
        Beziehe(betrag);
        konto.ZahleEin(betrag);
    }
    public decimal ErmittleZinssatz()
    {
        if (Guthaben < 0)
        {
            return AktivZins;
        }
        else if (Guthaben < 10000m)
        {
            return Habenzins;
        }
        else if (Guthaben < 50000m)
        {
            return Habenzins - 0.5m;
        }
        else if (Status == Kontostatus.VIP)
        {
            return Habenzins - 0.75m;
        }
        else
        {
            return Habenzins - 1m;
        }
    }

    public void SchreibeZinsGut(int anzahlTage)
    {
        decimal zinssatz = ErmittleZinssatz();

        aufgelaufeneZinsen += Guthaben * zinssatz
                             * anzahlTage / 36000m;
    }
    public void BerechneTageszins()
    {
        SchreibeZinsGut(1);
    }
    public virtual void SchliesseKontAb()
    {
        Guthaben += Math.Round(aufgelaufeneZinsen, 2);
        Guthaben -= Jahresgebuehr;

        aufgelaufeneZinsen = 0m;
    }
}