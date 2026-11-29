namespace BankkontoLib;

public class Jugendkonto : Bankkonto
{
    public override decimal Habenzins => 3m;
    public const decimal Bezugslimite = 500m;
    public Jugendkonto(int alter)
    {
        if (alter < 0 || alter >= 20)
        {
            throw new ArgumentException("AltersgrenzeJugendkonto");
        }
    }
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