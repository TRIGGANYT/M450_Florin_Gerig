using MoqedCalculator;

namespace RechnerTest
{
    [TestClass]
    public sealed class WaehrungsumrechnungTests
    {
        [TestMethod]
        public void ConvertChfToUsdMultipliziertMitStubKurs()
        {
            // Arrange
            var calculator = new Calculator(new ExchangeRateStub());

            // Act
            double usd = calculator.ConvertChfToUsd(10d);

            // Assert
            Assert.AreEqual(20d, usd);
        }
    }
}
