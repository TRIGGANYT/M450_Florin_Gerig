using BankkontoLib;

namespace BankkontoTests;

[TestClass]
public class JugendkontoTests
{
    [TestMethod]
    public void R7_1_UeberzugNichtErlaubt()
    {
        Jugendkonto konto = new Jugendkonto();

        Assert.ThrowsExactly<InvalidOperationException>(() => konto.Beziehe(50m));

        Assert.AreEqual(0m, konto.Guthaben);
    }

    [TestMethod]
    public void R13_1_BezugslimiteProBezug()
    {
        Jugendkonto konto = new Jugendkonto();
        konto.ZahleEin(1000m);

        konto.Beziehe(50m);
        konto.Beziehe(200m);

        Assert.ThrowsExactly<InvalidOperationException>(() => konto.Beziehe(600m));

        Assert.AreEqual(750m, konto.Guthaben);
    }

}