namespace BankkontoLib;

public class Jugendkonto : Bankkonto
{
    public override decimal Habenzins => 3m;
    public const decimal Bezugslimite = 500m;
    public override void Beziehe(decimal betrag)
    {
        if (betrag > Bezugslimite)
        {
            throw new InvalidOperationException("BezugslimiteProBezug");
        }
        if (Guthaben - betrag < 0)
        {
            throw new InvalidOperationException("UeberzugJugendkontoNichtErlaubt");
        }
        base.Beziehe(betrag);
    }
}