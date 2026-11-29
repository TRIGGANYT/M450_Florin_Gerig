using BankkontoLib;

namespace BankkontoTests;

[TestClass]
public class SparkontoTests
{
    [TestMethod]
    public void R3_1_UeberzugNichtErlaubt()
    {
        Sparkonto konto = new Sparkonto();

        Assert.ThrowsExactly<InvalidOperationException>(() => konto.Beziehe(50m));

        Assert.AreEqual(0m, konto.Guthaben);
    }
}