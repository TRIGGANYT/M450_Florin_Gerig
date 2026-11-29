using BankkontoLib;

namespace BankkontoTests;

[TestClass]
public class BankkontoTests
{
    [TestMethod]
    public void NeuesKonto_GuthabenIstNull()
    {
        Bankkonto konto = new Bankkonto();

        decimal guthaben = konto.Guthaben;

        Assert.AreEqual(0m, guthaben);
    }

    [TestMethod]
    public void KontoNummern_SindEindeutig()
    {
        Bankkonto konto1 = new Bankkonto();
        Bankkonto konto2 = new Bankkonto();
        Assert.AreNotEqual(konto1.KontoNummer, konto2.KontoNummer);
    }
}