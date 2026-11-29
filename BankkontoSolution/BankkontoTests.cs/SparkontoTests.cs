using BankkontoLib;

namespace BankkontoTests;

[TestClass]
public class SparkontoTests
{
    [TestMethod]
    public void R3_1_UeberzugNichtErlaubt()
    {
        Sparkonto konto = new Sparkonto();

        Assert.ThrowsExactly<InvalidOperationException>(() => konto.Beziehe(50m));

        Assert.AreEqual(0m, konto.Guthaben);
    }

    [TestMethod]
    public void R3_2_UnterhalbGuthaben()
    {
        Sparkonto konto = new Sparkonto();
        konto.ZahleEin(100m);

        konto.Beziehe(99.99m);

        Assert.AreEqual(0.01m, konto.Guthaben);
    }

    [TestMethod]
    public void R3_3_GenauGuthaben()
    {
        Sparkonto konto = new Sparkonto();
        konto.ZahleEin(100m);

        konto.Beziehe(100m);

        Assert.AreEqual(0m, konto.Guthaben);
    }

    [TestMethod]
    public void R3_4_OberhalbGuthaben()
    {
        Sparkonto konto = new Sparkonto();
        konto.ZahleEin(100m);

        Assert.ThrowsExactly<InvalidOperationException>(() => konto.Beziehe(100.01m));

        Assert.AreEqual(100m, konto.Guthaben);
    }

    [TestMethod]
    public void R1_SparkontoZinsberechnung()
    {
        Sparkonto konto = new Sparkonto();
        konto.ZahleEin(1000m);

        konto.SchreibeZinsGut(360);
        konto.SchliesseKontAb();

        Assert.AreEqual(1020m, konto.Guthaben);
    }

    [TestMethod]
    public void R10_SparkontoKeineGebuehren()
    {
        Sparkonto konto = new Sparkonto();
        konto.ZahleEin(1000m);

        konto.SchliesseKontAb();

        Assert.AreEqual(1000m, konto.Guthaben);
    }
}