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

    [TestMethod]
    public void ZahleEin_ErhoehtGuthaben()
    {
        Bankkonto konto = new Bankkonto();
        konto.ZahleEin(1000m);
        Assert.AreEqual(1000m, konto.Guthaben);
    }

    [TestMethod]
    public void ZahleEin_MehrereEinzahlungen()
    {
        Bankkonto konto = new Bankkonto();
        konto.ZahleEin(1000m);
        konto.ZahleEin(500m);
        Assert.AreEqual(1500m, konto.Guthaben);
    }

    [TestMethod]
    public void Beziehe_VerringertGuthaben()
    {
        Bankkonto konto = new Bankkonto();
        konto.ZahleEin(1000m);
        konto.Beziehe(500m);
        Assert.AreEqual(500m, konto.Guthaben);
    }

    [TestMethod]
    public void Beziehe_NegativesGuthaben()
    {
        Bankkonto konto = new Bankkonto();
        konto.Beziehe(500m);
        Assert.AreEqual(-500m, konto.Guthaben);
    }
}