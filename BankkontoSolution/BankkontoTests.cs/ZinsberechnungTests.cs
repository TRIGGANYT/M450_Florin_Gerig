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
}