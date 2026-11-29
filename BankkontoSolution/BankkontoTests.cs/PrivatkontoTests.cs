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
}