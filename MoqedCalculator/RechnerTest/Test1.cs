using MoqedCalculator;

namespace RechnerTest
{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        [DataRow(10d, 5d, 2d)]
        [DataRow(1_000_000_000_000d, 2d, 500_000_000_000d)]
        [DataRow(-1_000_000_000_000d, 2d, -500_000_000_000d)]
        [DataRow(1_000_000_000_000d, 1_000_000_000_000d, 1d)]
        [DataRow(1_000_000_000_000d, -1_000_000_000_000d, -1d)]
        [DataRow(500_000_000_000d, 0.5d, 1_000_000_000_000d)]
        [DataRow(-500_000_000_000d, 0.5d, -1_000_000_000_000d)]
        public void DivideGibtBeiGueltigenWertenDenQuotientenZurueck(double left, double right, double erwartet)
        {
            Calculator calculator = new Calculator();

            Assert.AreEqual(erwartet, calculator.Divide(left, right));
        }

        [TestMethod]
        public void DivideByZero()
        {
            Calculator calculator = new Calculator();

            Assert.ThrowsExactly<DivideByZeroException>(() => calculator.Divide(10,0));
        }

        [TestMethod]
        [DataRow(1_000_000_000_001d, 12d, "left")]
        [DataRow(-1_000_000_000_001d, 12d, "left")]
        [DataRow(12d, 1_000_000_000_001d, "right")]
        [DataRow(12d, -1_000_000_000_001d, "right")]
        public void DivideWirftBeiOperandAusserhalbDesWertebereichs(double left, double right, string parameterName)
        {
            Calculator calculator = new Calculator();

            var exception = Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => calculator.Divide(left, right));

            Assert.AreEqual(parameterName, exception.ParamName);
            StringAssert.Contains(exception.Message, "10^12");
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
