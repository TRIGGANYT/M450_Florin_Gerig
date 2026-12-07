using Moq;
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

        [TestMethod]
        [DataRow(Currency.CHF, Currency.USD, 10d, 1.25d, 12.5d)]
        [DataRow(Currency.USD, Currency.CHF, 10d, 0.80d, 8d)]
        public void UmrechnungVerwendetEinmalDenPassendenKurs(
            Currency ausgangswaehrung, Currency zielwaehrung, double betrag, double kurs, double erwartet)
        {
            // Arrange
            var exProvider = new Mock<IExchangeRateProvider>();
            exProvider.Setup(p => p.GetRate(zielwaehrung, ausgangswaehrung)).Returns(kurs);
            var calculator = new Calculator(exProvider.Object);

            // Act
            double ergebnis = ausgangswaehrung == Currency.CHF
                ? calculator.ConvertChfToUsd(betrag)
                : calculator.ConvertUsdToChf(betrag);

            // Assert
            Assert.AreEqual(erwartet, ergebnis, 1e-9);
            exProvider.Verify(p => p.GetRate(zielwaehrung, ausgangswaehrung), Times.Once());
            exProvider.VerifyNoOtherCalls();
        }
    }
}
