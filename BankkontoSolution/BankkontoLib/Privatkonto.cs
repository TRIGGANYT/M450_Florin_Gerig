namespace BankkontoLib;

public class Privatkonto : Bankkonto
{
    public const decimal Ueberzugslimite = 200m;
    public override decimal Jahresgebuehr => 50m;
    private int anzahlZahlungsauftraege = 0;
    public const decimal Zahlungsauftragsgebuehr = 2m;

    public override void Beziehe(decimal betrag)
    {
        if (Guthaben - betrag < -Ueberzugslimite)
        {
            throw new InvalidOperationException("MaximalbetragUeberzugErreicht");
        }

        base.Beziehe(betrag);
    }
    public void Zahlungsauftrag(Bankkonto zielkonto,
                                decimal betrag)
    {
        decimal gebuehr = 0m;

        if (anzahlZahlungsauftraege >= 10)
        {
            gebuehr = Zahlungsauftragsgebuehr;
        }

        Beziehe(betrag + gebuehr);
        zielkonto.ZahleEin(betrag);

        anzahlZahlungsauftraege++;
    }
    public override void SchliesseKontAb()
    {
        base.SchliesseKontAb();

        anzahlZahlungsauftraege = 0;
    }
}