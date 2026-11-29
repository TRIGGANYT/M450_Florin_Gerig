using BankkontoLib;

namespace BankkontoTests;

[TestClass]
public class ZinsberechnungTests
{
    [TestMethod]
    public void ÄK2_GuthabenUnter10000()
    {
        Sparkonto konto = new Sparkonto();
        konto.ZahleEin(5000m);

        konto.SchreibeZinsGut(360);
        konto.SchliesseKontAb();

        Assert.AreEqual(5100m, konto.Guthaben);
    }

    [TestMethod]
    public void ÄK3_GuthabenAb10000()
    {
        Sparkonto konto = new Sparkonto();
        konto.ZahleEin(20000m);

        konto.SchreibeZinsGut(360);
        konto.SchliesseKontAb();

        Assert.AreEqual(20300m, konto.Guthaben);
    }

    [TestMethod]
    public void ÄK4_VIPAb50000()
    {
        Sparkonto konto = new Sparkonto();
        konto.Status = Kontostatus.VIP;
        konto.ZahleEin(80000m);

        konto.SchreibeZinsGut(360);
        konto.SchliesseKontAb();

        Assert.AreEqual(81000m, konto.Guthaben);
    }

    [TestMethod]
    public void ÄK5_StandardAb50000()
    {
        Sparkonto konto = new Sparkonto();
        konto.Status = Kontostatus.Standard;
        konto.ZahleEin(80000m);

        konto.SchreibeZinsGut(360);
        konto.SchliesseKontAb();

        Assert.AreEqual(80800m, konto.Guthaben);
    }

    [TestMethod]
    [DataRow(-0.01, 5.0)]
    [DataRow(0.00, 1.0)]
    [DataRow(0.01, 1.0)]
    public void G1_GrenzwertNull(
    double guthaben, double erwarteterZins)
    {
        Privatkonto konto = new Privatkonto();

        if (guthaben < 0)
        {
            konto.Beziehe(-(decimal)guthaben);
        }
        else
        {
            konto.ZahleEin((decimal)guthaben);
        }

        decimal zinssatz = konto.ErmittleZinssatz();

        Assert.AreEqual((decimal)erwarteterZins, zinssatz);
    }
}