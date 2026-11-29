namespace BankkontoLib;

public class Privatkonto : Bankkonto
{
    public const decimal Ueberzugslimite = 200m;

    public override void Beziehe(decimal betrag)
    {
        if (Guthaben - betrag < -Ueberzugslimite)
        {
            throw new InvalidOperationException(
                "MaximalbetragUeberzugErreicht");
        }

        base.Beziehe(betrag);
    }
}