using BankkontoLib;

namespace BankkontoTests;

[TestClass]
public class JugendkontoTests
{
    [TestMethod]
    public void R7_1_UeberzugNichtErlaubt()
    {
        Jugendkonto konto = new Jugendkonto();

        Assert.ThrowsExactly<InvalidOperationException>(() => konto.Beziehe(50m));

        Assert.AreEqual(0m, konto.Guthaben);
    }
}