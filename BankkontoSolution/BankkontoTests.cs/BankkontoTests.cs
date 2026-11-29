using BankkontoLib;

namespace BankkontoTests;

[TestClass]
public class BankkontoTests
{
    [TestMethod]
    public void NeuesKonto_GuthabenIstNull()
    {
        // Arrange
        Bankkonto konto = new Bankkonto();

        // Act
        decimal guthaben = konto.Guthaben;

        // Assert
        Assert.AreEqual(0m, guthaben);
    }
}