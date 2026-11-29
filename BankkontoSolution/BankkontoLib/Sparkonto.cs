namespace BankkontoLib;

public class Sparkonto : Bankkonto
{
    public override decimal Habenzins => 2m;
    public override void Beziehe(decimal betrag)
    {
        if (Guthaben - betrag < 0)
        {
            throw new InvalidOperationException("UeberzugSparkontoNichtErlaubt");
        }

        base.Beziehe(betrag);
    }
}