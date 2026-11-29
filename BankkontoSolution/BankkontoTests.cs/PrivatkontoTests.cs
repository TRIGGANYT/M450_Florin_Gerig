using BankkontoLib;

namespace BankkontoTests;

[TestClass]
public class PrivatkontoTests
{
    [TestMethod]
    public void R2_1_MaximalbetragUeberziehung()
    {
        Privatkonto konto = new Privatkonto();

        konto.Beziehe(50m);
        konto.Beziehe(100m);

        Assert.ThrowsExactly<InvalidOperationException>(() => konto.Beziehe(100m));

        Assert.AreEqual(-150m, konto.Guthaben);
    }

    [TestMethod]
    public void R2_2_UnterhalbUeberzugslimite()
    {
        Privatkonto konto = new Privatkonto();

        konto.Beziehe(199.99m);

        Assert.AreEqual(-199.99m, konto.Guthaben);
    }

    [TestMethod]
    public void R2_3_GenauUeberzugslimite()
    {
        Privatkonto konto = new Privatkonto();

        konto.Beziehe(200m);

        Assert.AreEqual(-200m, konto.Guthaben);
    }

    [TestMethod]
    public void R2_4_OberhalbUeberzugslimite()
    {
        Privatkonto konto = new Privatkonto();

        Assert.ThrowsExactly<InvalidOperationException>(
            () => konto.Beziehe(200.01m));

        Assert.AreEqual(0m, konto.Guthaben);
    }
}