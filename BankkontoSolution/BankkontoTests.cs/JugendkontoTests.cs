using BankkontoLib;

namespace BankkontoTests;

[TestClass]
public class JugendkontoTests
{
    [TestMethod]
    public void R7_1_UeberzugNichtErlaubt()
    {
        Jugendkonto konto = new Jugendkonto(18);

        Assert.ThrowsExactly<InvalidOperationException>(() => konto.Beziehe(50m));

        Assert.AreEqual(0m, konto.Guthaben);
    }

    [TestMethod]
    public void R13_1_BezugslimiteProBezug()
    {
        Jugendkonto konto = new Jugendkonto(18);
        konto.ZahleEin(1000m);

        konto.Beziehe(50m);
        konto.Beziehe(200m);

        Assert.ThrowsExactly<InvalidOperationException>(() => konto.Beziehe(600m));

        Assert.AreEqual(750m, konto.Guthaben);
    }

    [TestMethod]
    public void R7_2_UnterhalbGuthaben()
    {
        Jugendkonto konto = new Jugendkonto(18);
        konto.ZahleEin(100m);

        konto.Beziehe(99.99m);

        Assert.AreEqual(0.01m, konto.Guthaben);
    }

    [TestMethod]
    public void R7_3_GenauGuthaben()
    {
        Jugendkonto konto = new Jugendkonto(18);
        konto.ZahleEin(100m);

        konto.Beziehe(100m);

        Assert.AreEqual(0m, konto.Guthaben);
    }

    [TestMethod]
    public void R7_4_OberhalbGuthaben()
    {
        Jugendkonto konto = new Jugendkonto(18);
        konto.ZahleEin(100m);

        Assert.ThrowsExactly<InvalidOperationException>(() => konto.Beziehe(100.01m));

        Assert.AreEqual(100m, konto.Guthaben);
    }

    [TestMethod]
    public void R13_2_UnterhalbBezugslimite()
    {
        Jugendkonto konto = new Jugendkonto(18);
        konto.ZahleEin(1000m);

        konto.Beziehe(499.99m);

        Assert.AreEqual(500.01m, konto.Guthaben);
    }

    [TestMethod]
    public void R13_3_GenauBezugslimite()
    {
        Jugendkonto konto = new Jugendkonto(18);
        konto.ZahleEin(1000m);

        konto.Beziehe(500m);

        Assert.AreEqual(500m, konto.Guthaben);
    }

    [TestMethod]
    public void R13_4_OberhalbBezugslimite()
    {
        Jugendkonto konto = new Jugendkonto(18);
        konto.ZahleEin(1000m);

        Assert.ThrowsExactly<InvalidOperationException>(() => konto.Beziehe(500.01m));

        Assert.AreEqual(1000m, konto.Guthaben);
    }

    [TestMethod]
    public void R8_JugendkontoHatVorzugszins()
    {
        Jugendkonto jugendkonto = new Jugendkonto(18);
        Privatkonto privatkonto = new Privatkonto();
        Sparkonto sparkonto = new Sparkonto();

        Assert.IsTrue(jugendkonto.Habenzins > privatkonto.Habenzins);

        Assert.IsTrue(jugendkonto.Habenzins > sparkonto.Habenzins);
    }

    [TestMethod]
    public void R8_JugendkontoZinsberechnung()
    {
        Jugendkonto konto = new Jugendkonto(18); ;
        konto.ZahleEin(1000m);

        konto.SchreibeZinsGut(360);
        konto.SchliesseKontAb();

        Assert.AreEqual(1030m, konto.Guthaben);
    }

    [TestMethod]
    public void R6_1_UnterAltersgrenze()
    {
        Jugendkonto konto = new Jugendkonto(19);

        Assert.IsNotNull(konto);
    }

    [TestMethod]
    public void R6_2_GenauAltersgrenze()
    {
        Assert.ThrowsExactly<ArgumentException>(() => new Jugendkonto(20));
    }

    [TestMethod]
    public void R6_3_OberhalbAltersgrenze()
    {
        Assert.ThrowsExactly<ArgumentException>(() => new Jugendkonto(21));
    }

    [TestMethod]
    public void R6_4_NegativesAlter()
    {
        Assert.ThrowsExactly<ArgumentException>(() => new Jugendkonto(-1));
    }

    [TestMethod]
    public void R10_JugendkontoKeineGebuehren()
    { 
        Jugendkonto konto = new Jugendkonto(18);
        konto.ZahleEin(1000m);

        konto.SchliesseKontAb();

        Assert.AreEqual(1000m, konto.Guthaben);
    }
}