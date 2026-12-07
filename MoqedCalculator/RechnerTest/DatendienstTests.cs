using Moq;
using MoqedCalculator;

namespace RechnerTest
{
    [TestClass]
    public sealed class DatendienstTests
    {
        [TestMethod]
        public void CollectDataFromGibtSummeNullFuerEineLeereDatenquelleZurueck()
        {
            var dataService = new Mock<IDataService>();
            int ignorierterWert = 999;
            dataService.Setup(d => d.GetFirst(out ignorierterWert)).Returns(false);
            var calculator = new Calculator();

            double summe = calculator.CollectDataFrom(dataService.Object);

            Assert.AreEqual(0d, summe);
            dataService.Verify(d => d.GetFirst(out It.Ref<int>.IsAny), Times.Once());
            dataService.Verify(d => d.GetNext(out It.Ref<int>.IsAny), Times.Never());
            dataService.VerifyNoOtherCalls();
        }

        [TestMethod]
        public void CollectDataFromSummiertVerschiedeneWerteInLesereihenfolge()
        {
            var dataService = new Mock<IDataService>(MockBehavior.Strict);
            var sequence = new MockSequence();
            int ersterWert = 10;
            int zweiterWert = -4;
            int dritterWert = 3;
            int ignorierterWert = 999;
            dataService.InSequence(sequence).Setup(d => d.GetFirst(out ersterWert)).Returns(true);
            dataService.InSequence(sequence).Setup(d => d.GetNext(out zweiterWert)).Returns(true);
            dataService.InSequence(sequence).Setup(d => d.GetNext(out dritterWert)).Returns(true);
            dataService.InSequence(sequence).Setup(d => d.GetNext(out ignorierterWert)).Returns(false);
            var calculator = new Calculator();

            double summe = calculator.CollectDataFrom(dataService.Object);

            Assert.AreEqual(9d, summe);
            dataService.Verify(d => d.GetFirst(out It.Ref<int>.IsAny), Times.Once());
            dataService.Verify(d => d.GetNext(out It.Ref<int>.IsAny), Times.Exactly(3));
            dataService.VerifyNoOtherCalls();
        }

        [TestMethod]
        public void CollectDataFromSummiertUeberDenIntWertebereichHinaus()
        {
            var dataService = new Mock<IDataService>();
            int wert = int.MaxValue;
            dataService.Setup(d => d.GetFirst(out wert)).Returns(true);
            dataService.SetupSequence(d => d.GetNext(out wert))
                .Returns(true)
                .Returns(true)
                .Returns(false);
            var calculator = new Calculator();

            double summe = calculator.CollectDataFrom(dataService.Object);

            Assert.AreEqual(6_442_450_941d, summe);
            dataService.Verify(d => d.GetFirst(out It.Ref<int>.IsAny), Times.Once());
            dataService.Verify(d => d.GetNext(out It.Ref<int>.IsAny), Times.Exactly(3));
            dataService.VerifyNoOtherCalls();
        }
    }
}
