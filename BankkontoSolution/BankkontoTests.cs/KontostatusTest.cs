using BankkontoLib;

namespace BankkontoTests;

[TestClass]
public class KontostatusTests
{
    [TestMethod]
    public void NeuesKonto_StatusIstStandard()
    {
        Bankkonto konto = new Privatkonto();

        Assert.AreEqual(Kontostatus.Standard, konto.Status);
    }

    [TestMethod]
    public void Konto_StatusKannVIPSein()
    {
        Bankkonto konto = new Privatkonto();

        konto.Status = Kontostatus.VIP;

        Assert.AreEqual(Kontostatus.VIP, konto.Status);
    }
}