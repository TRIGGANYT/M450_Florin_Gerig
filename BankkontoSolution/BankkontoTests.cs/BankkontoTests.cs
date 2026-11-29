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

    [TestMethod]
    public void Transferiere_UeberweistGeld()
    {
        Bankkonto konto1 = new Bankkonto();
        Bankkonto konto2 = new Bankkonto();
        konto1.ZahleEin(1000m);

        konto1.Transferiere(konto2, 400m);

        Assert.AreEqual(600m, konto1.Guthaben);
        Assert.AreEqual(400m, konto2.Guthaben);
    }

    [TestMethod]
    public void Zinssaetze_SindDefiniert()
    {
        Assert.AreEqual(1m, Bankkonto.PassivZins);
        Assert.AreEqual(5m, Bankkonto.AktivZins);
    }

    [TestMethod]
    public void Kontoabschluss_PositiverZins()
    {
        Bankkonto konto = new Bankkonto();
        konto.ZahleEin(1000m);

        konto.SchreibeZinsGut(360);
        konto.SchliesseKontAb();

        Assert.AreEqual(1010m, konto.Guthaben);
    }

    [TestMethod]
    public void Kontoabschluss_NegativerZins()
    {
        Bankkonto konto = new Bankkonto();
        konto.Beziehe(1000m);

        konto.SchreibeZinsGut(360);
        konto.SchliesseKontAb();

        Assert.AreEqual(-1050m, konto.Guthaben);
    }

    [TestMethod]
    public void ZinsErstBeiKontoabschlussGebucht()
    {
        Bankkonto konto = new Bankkonto();
        konto.ZahleEin(1000m);

        konto.SchreibeZinsGut(360);

        Assert.AreEqual(1000m, konto.Guthaben);
    }

    [TestMethod]
    public void Kontoabschluss_KeineDoppeltenZinsen()
    {
        Bankkonto konto = new Bankkonto();
        konto.ZahleEin(1000m);
        konto.SchreibeZinsGut(360);

        konto.SchliesseKontAb();
        konto.SchliesseKontAb();

        Assert.AreEqual(1010m, konto.Guthaben);
    }

}