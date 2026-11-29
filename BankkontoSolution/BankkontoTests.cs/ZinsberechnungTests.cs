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

    [TestMethod]
    [DataRow(9999.99, Kontostatus.Standard, 2.0)]
    [DataRow(10000.00, Kontostatus.Standard, 1.5)]
    [DataRow(10000.01, Kontostatus.Standard, 1.5)]
    [DataRow(9999.99, Kontostatus.VIP, 2.0)]
    [DataRow(10000.00, Kontostatus.VIP, 1.5)]
    [DataRow(10000.01, Kontostatus.VIP, 1.5)]
    public void G2_Grenzwert10000(
    double guthaben,
    Kontostatus status,
    double erwarteterZins)
    {
        Sparkonto konto = new Sparkonto();
        konto.Status = status;
        konto.ZahleEin((decimal)guthaben);

        decimal zinssatz = konto.ErmittleZinssatz();

        Assert.AreEqual((decimal)erwarteterZins, zinssatz);
    }

    [TestMethod]
    [DataRow(49999.99, Kontostatus.Standard, 1.5)]
    [DataRow(50000.00, Kontostatus.Standard, 1.0)]
    [DataRow(50000.01, Kontostatus.Standard, 1.0)]
    [DataRow(49999.99, Kontostatus.VIP, 1.5)]
    [DataRow(50000.00, Kontostatus.VIP, 1.25)]
    [DataRow(50000.01, Kontostatus.VIP, 1.25)]
    public void G3_Grenzwert50000(
    double guthaben,
    Kontostatus status,
    double erwarteterZins)
    {
        Sparkonto konto = new Sparkonto();
        konto.Status = status;
        konto.ZahleEin((decimal)guthaben);

        decimal zinssatz = konto.ErmittleZinssatz();

        Assert.AreEqual((decimal)erwarteterZins, zinssatz);
    }

    [TestMethod]
    [DataRow(99999.99, Kontostatus.Standard, 1.0)]
    [DataRow(100000.00, Kontostatus.Standard, 1.0)]
    [DataRow(100000.01, Kontostatus.Standard, 1.0)]
    [DataRow(99999.99, Kontostatus.VIP, 1.25)]
    [DataRow(100000.00, Kontostatus.VIP, 1.25)]
    [DataRow(100000.01, Kontostatus.VIP, 1.25)]
    public void G4_Grenzwert100000(
    double guthaben,
    Kontostatus status,
    double erwarteterZins)
    {
        Sparkonto konto = new Sparkonto();
        konto.Status = status;
        konto.ZahleEin((decimal)guthaben);

        decimal zinssatz = konto.ErmittleZinssatz();

        Assert.AreEqual((decimal)erwarteterZins, zinssatz);
    }
}