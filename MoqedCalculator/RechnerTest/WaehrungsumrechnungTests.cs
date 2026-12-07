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
        public void ConvertChfToUsdFragtEinmalDenKursUsdProChfAb()
        {
            // Arrange
            var exProvider = new Mock<IExchangeRateProvider>();
            exProvider.Setup(p => p.GetRate(Currency.USD, Currency.CHF)).Returns(1.25d);
            var calculator = new Calculator(exProvider.Object);

            // Act
            double usd = calculator.ConvertChfToUsd(10d);

            // Assert
            Assert.AreEqual(12.5d, usd, 1e-9);
            exProvider.Verify(p => p.GetRate(Currency.USD, Currency.CHF), Times.Once());
            exProvider.VerifyNoOtherCalls();
        }

        [TestMethod]
        public void ConvertUsdToChfFragtEinmalDenKursChfProUsdAb()
        {
            // Arrange
            var exProvider = new Mock<IExchangeRateProvider>();
            exProvider.Setup(p => p.GetRate(Currency.CHF, Currency.USD)).Returns(0.80d);
            var calculator = new Calculator(exProvider.Object);

            // Act
            double chf = calculator.ConvertUsdToChf(10d);

            // Assert
            Assert.AreEqual(8d, chf, 1e-9);
            exProvider.Verify(p => p.GetRate(Currency.CHF, Currency.USD), Times.Once());
            exProvider.VerifyNoOtherCalls();
        }
    }
}
