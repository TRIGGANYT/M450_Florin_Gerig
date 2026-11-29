using BankkontoLib;

namespace BankkontoTests;

[TestClass]
public class BankkontoTests
{
    private class Testkonto : Bankkonto
    {
    }

    [TestMethod]
    public void NeuesKonto_GuthabenIstNull()
    {
        Bankkonto konto = new Testkonto();

        decimal guthaben = konto.Guthaben;

        Assert.AreEqual(0m, guthaben);
    }

    [TestMethod]
    public void KontoNummern_SindEindeutig()
    {
        Bankkonto konto1 = new Testkonto();
        Bankkonto konto2 = new Testkonto();

        Assert.AreNotEqual(konto1.KontoNummer, konto2.KontoNummer);
    }

    [TestMethod]
    public void ZahleEin_ErhoehtGuthaben()
    {
        Bankkonto konto = new Testkonto();
        konto.ZahleEin(1000m);
        Assert.AreEqual(1000m, konto.Guthaben);
    }

    [TestMethod]
    public void ZahleEin_MehrereEinzahlungen()
    {
        Bankkonto konto = new Testkonto();

        konto.ZahleEin(1000m);
        konto.ZahleEin(500m);

        Assert.AreEqual(1500m, konto.Guthaben);
    }

    [TestMethod]
    public void Beziehe_VerringertGuthaben()
    {
        Bankkonto konto = new Testkonto();
        konto.ZahleEin(1000m);

        konto.Beziehe(500m);

        Assert.AreEqual(500m, konto.Guthaben);
    }

    [TestMethod]
    public void Beziehe_NegativesGuthaben()
    {
        Bankkonto konto = new Testkonto();
        konto.Beziehe(500m);
        Assert.AreEqual(-500m, konto.Guthaben);
    }

    [TestMethod]
    public void Transferiere_UeberweistGeld()
    {
        Bankkonto konto1 = new Testkonto();
        Bankkonto konto2 = new Testkonto();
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
        Bankkonto konto = new Testkonto();
        konto.ZahleEin(1000m);

        konto.SchreibeZinsGut(360);
        konto.SchliesseKontAb();

        Assert.AreEqual(1010m, konto.Guthaben);
    }

    [TestMethod]
    public void Kontoabschluss_NegativerZins()
    {
        Bankkonto konto = new Testkonto();
        konto.Beziehe(1000m);

        konto.SchreibeZinsGut(360);
        konto.SchliesseKontAb();

        Assert.AreEqual(-1050m, konto.Guthaben);
    }

    [TestMethod]
    public void ZinsErstBeiKontoabschlussGebucht()
    {
        Bankkonto konto = new Testkonto();
        konto.ZahleEin(1000m);

        konto.SchreibeZinsGut(360);

        Assert.AreEqual(1000m, konto.Guthaben);
    }

    [TestMethod]
    public void Kontoabschluss_KeineDoppeltenZinsen()
    {
        Bankkonto konto = new Testkonto();
        konto.ZahleEin(1000m);
        konto.SchreibeZinsGut(360);

        konto.SchliesseKontAb();
        konto.SchliesseKontAb();

        Assert.AreEqual(1010m, konto.Guthaben);
    }

    [TestMethod]
    public void Bankkonto_Jahresabschluss_Validierung()
    {
        Bankkonto konto = new Testkonto();

        // 1. März
        konto.ZahleEin(1000m);

        // 1. Juli
        konto.SchreibeZinsGut(120);
        konto.ZahleEin(1000m);

        // 1. August
        konto.SchreibeZinsGut(30);
        konto.Beziehe(3000m);

        // 1. Oktober
        konto.SchreibeZinsGut(60);
        konto.ZahleEin(2000m);

        // 31. Dezember
        konto.SchreibeZinsGut(90);
        konto.SchliesseKontAb();

        Assert.AreEqual(999.17m, konto.Guthaben);
    }

    [TestMethod]
    public void S2_1_Einzahlung()
    {
        Bankkonto konto = new Testkonto();

        konto.ZahleEin(20m);
        Assert.AreEqual(20m, konto.Guthaben);

        konto.ZahleEin(2000m);
        Assert.AreEqual(2020m, konto.Guthaben);

        konto.ZahleEin(20000000m);

        Assert.AreEqual(20002020m, konto.Guthaben);
    }

    [TestMethod]
    public void S4_1_BetragAbheben()
    {
        Bankkonto konto = new Privatkonto();
        konto.ZahleEin(1000m);

        konto.Beziehe(100m);

        Assert.AreEqual(900m, konto.Guthaben);
    }

    [TestMethod]
    public void R1_PrivatkontoHatTieferenZins()
    {
        Privatkonto privatkonto = new Privatkonto();
        Sparkonto sparkonto = new Sparkonto();

        Assert.IsTrue(privatkonto.Habenzins < sparkonto.Habenzins);
    }

    [TestMethod]
    public void R5_ZinsenSindNichtKundenabhaengig()
    {
        Privatkonto privatkonto1 = new Privatkonto();
        Privatkonto privatkonto2 = new Privatkonto();

        Sparkonto sparkonto1 = new Sparkonto();
        Sparkonto sparkonto2 = new Sparkonto();

        Jugendkonto jugendkonto1 = new Jugendkonto(18);
        Jugendkonto jugendkonto2 = new Jugendkonto(18);

        Assert.AreEqual(privatkonto1.Habenzins, privatkonto2.Habenzins);

        Assert.AreEqual(sparkonto1.Habenzins, sparkonto2.Habenzins);

        Assert.AreEqual(jugendkonto1.Habenzins, jugendkonto2.Habenzins);
    }

    [TestMethod]
    public void R12_2_ZehnZahlungsauftraegeKostenlos()
    {
        Privatkonto konto = new Privatkonto();
        Sparkonto zielkonto = new Sparkonto();
        konto.ZahleEin(1000m);

        for (int i = 0; i < 10; i++)
        {
            konto.Zahlungsauftrag(zielkonto, 10m);
        }

        Assert.AreEqual(900m, konto.Guthaben);
        Assert.AreEqual(100m, zielkonto.Guthaben);
    }

    [TestMethod]
    public void R12_3_ElfterZahlungsauftragKostenpflichtig()
    {
        Privatkonto konto = new Privatkonto();
        Sparkonto zielkonto = new Sparkonto();
        konto.ZahleEin(1000m);

        for (int i = 0; i < 11; i++)
        {
            konto.Zahlungsauftrag(zielkonto, 10m);
        }

        Assert.AreEqual(888m, konto.Guthaben);
        Assert.AreEqual(110m, zielkonto.Guthaben);
    }

    [TestMethod]
    public void R12_4_ZwoelfZahlungsauftraege()
    {
        Privatkonto konto = new Privatkonto();
        Sparkonto zielkonto = new Sparkonto();
        konto.ZahleEin(1000m);

        for (int i = 0; i < 12; i++)
        {
            konto.Zahlungsauftrag(zielkonto, 10m);
        }

        Assert.AreEqual(876m, konto.Guthaben);
        Assert.AreEqual(120m, zielkonto.Guthaben);
    }

    [TestMethod]
    public void R12_5_ZaehlerWirdJaehrlichZurueckgesetzt()
    {
        Privatkonto konto = new Privatkonto();
        Sparkonto zielkonto = new Sparkonto();
        konto.ZahleEin(1000m);

        for (int i = 0; i < 10; i++)
        {
            konto.Zahlungsauftrag(zielkonto, 10m);
        }

        konto.SchliesseKontAb();
        konto.Zahlungsauftrag(zielkonto, 10m);

        Assert.AreEqual(840m, konto.Guthaben);
    }

    [TestMethod]
    public void R15_1_TaeglicherHabenzins()
    {
        Bankkonto konto = new Testkonto();
        konto.ZahleEin(3600m);

        konto.BerechneTageszins();

        Assert.AreEqual(3600m, konto.Guthaben);

        konto.SchliesseKontAb();

        Assert.AreEqual(3600.10m, konto.Guthaben);
    }

    [TestMethod]
    public void R15_2_TaeglicherSollzins()
    {
        Bankkonto konto = new Testkonto();
        konto.Beziehe(3600m);

        konto.BerechneTageszins();

        Assert.AreEqual(-3600m, konto.Guthaben);

        konto.SchliesseKontAb();

        Assert.AreEqual(-3600.50m, konto.Guthaben);
    }

    [TestMethod]
    public void R15_3_TageszinsenWerdenAufsummiert()
    {
        Bankkonto konto = new Testkonto();
        konto.ZahleEin(3600m);

        konto.BerechneTageszins();
        konto.BerechneTageszins();
        konto.BerechneTageszins();

        Assert.AreEqual(3600m, konto.Guthaben);

        konto.SchliesseKontAb();

        Assert.AreEqual(3600.30m, konto.Guthaben);
    }

    [TestMethod]
    public void R15_4_ZinsenBeiWechselndemGuthaben()
    {
        Bankkonto konto = new Testkonto();
        konto.ZahleEin(3600m);

        konto.BerechneTageszins();

        konto.ZahleEin(3600m);
        konto.BerechneTageszins();

        konto.SchliesseKontAb();

        Assert.AreEqual(7200.30m, konto.Guthaben);
    }
}