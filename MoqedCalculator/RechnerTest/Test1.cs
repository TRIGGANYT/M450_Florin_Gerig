using MoqedCalculator;

namespace RechnerTest
{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        public void Divide()
        {
            Calculator calculator = new Calculator();

            double result = calculator.Divide(10, 5);

            Assert.AreEqual(2.0, result);
        }

        [TestMethod]
        public void DivideByZero()
        {
            Calculator calculator = new Calculator();

            Assert.ThrowsExactly<DivideByZeroException>(() => calculator.Divide(10,0));
        }

        [TestMethod]
        [DataRow(1_000_000_000_001d)]
        [DataRow(-1_000_000_000_001d)]
        public void WertebereichLinks(double left)
        {
            Calculator calculator = new Calculator();

            var exception = Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => calculator.Divide(left, 12));

            Assert.AreEqual("left", exception.ParamName);
            StringAssert.Contains(exception.Message, "10^12");
        }

        [TestMethod]
        [DataRow(1_000_000_000_001d)]
        [DataRow(-1_000_000_000_001d)]
        public void WertebereichRechts(double right)
        {
            Calculator calculator = new Calculator();

            var exception = Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => calculator.Divide(12, right));

            Assert.AreEqual("right", exception.ParamName);
            StringAssert.Contains(exception.Message, "10^12");
        }

        [TestMethod]
        [DataRow(1_000_000_000_000d, 2d, 500_000_000_000d)]
        [DataRow(-1_000_000_000_000d, 2d, -500_000_000_000d)]
        [DataRow(1_000_000_000_000d, 1_000_000_000_000d, 1d)]
        [DataRow(1_000_000_000_000d, -1_000_000_000_000d, -1d)]
        [DataRow(500_000_000_000d, 0.5d, 1_000_000_000_000d)]
        [DataRow(-500_000_000_000d, 0.5d, -1_000_000_000_000d)]
        public void DivideErlaubtWerteAnDenGrenzen(double left, double right, double erwartet)
        {
            Calculator calculator = new Calculator();

            Assert.AreEqual(erwartet, calculator.Divide(left, right));
        }

        [TestMethod]
        [DataRow(500_000_000_000.5d)]
        [DataRow(-500_000_000_000.5d)]
        public void DivideWirftBeiErgebnisAusserhalbDesWertebereichs(double left)
        {
            Calculator calculator = new Calculator();

            var exception = Assert.ThrowsExactly<OverflowException>(() => calculator.Divide(left, 0.5d));

            StringAssert.Contains(exception.Message, "10^12");
        }
    }
}
