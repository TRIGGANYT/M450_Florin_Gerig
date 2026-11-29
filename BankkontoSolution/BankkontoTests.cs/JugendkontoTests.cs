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

    [TestMethod]
    public void R7_2_UnterhalbGuthaben()
    {
        Jugendkonto konto = new Jugendkonto();
        konto.ZahleEin(100m);

        konto.Beziehe(99.99m);

        Assert.AreEqual(0.01m, konto.Guthaben);
    }

    [TestMethod]
    public void R7_3_GenauGuthaben()
    {
        Jugendkonto konto = new Jugendkonto();
        konto.ZahleEin(100m);

        konto.Beziehe(100m);

        Assert.AreEqual(0m, konto.Guthaben);
    }

    [TestMethod]
    public void R7_4_OberhalbGuthaben()
    {
        Jugendkonto konto = new Jugendkonto();
        konto.ZahleEin(100m);

        Assert.ThrowsExactly<InvalidOperationException>(() => konto.Beziehe(100.01m));

        Assert.AreEqual(100m, konto.Guthaben);
    }

    [TestMethod]
    public void R13_2_UnterhalbBezugslimite()
    {
        Jugendkonto konto = new Jugendkonto();
        konto.ZahleEin(1000m);

        konto.Beziehe(499.99m);

        Assert.AreEqual(500.01m, konto.Guthaben);
    }

    [TestMethod]
    public void R13_3_GenauBezugslimite()
    {
        Jugendkonto konto = new Jugendkonto();
        konto.ZahleEin(1000m);

        konto.Beziehe(500m);

        Assert.AreEqual(500m, konto.Guthaben);
    }

    [TestMethod]
    public void R13_4_OberhalbBezugslimite()
    {
        Jugendkonto konto = new Jugendkonto();
        konto.ZahleEin(1000m);

        Assert.ThrowsExactly<InvalidOperationException>(() => konto.Beziehe(500.01m));

        Assert.AreEqual(1000m, konto.Guthaben);
    }
}