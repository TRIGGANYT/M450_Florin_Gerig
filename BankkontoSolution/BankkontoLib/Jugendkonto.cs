namespace BankkontoLib;

public class Jugendkonto : Bankkonto
{
    public override void Beziehe(decimal betrag)
    {
        if (Guthaben - betrag < 0)
        {
            throw new InvalidOperationException("UeberzugJugendkontoNichtErlaubt");
        }

        base.Beziehe(betrag);
    }
}