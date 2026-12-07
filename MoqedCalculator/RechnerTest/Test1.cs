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
        public void WertebereichLinks()
        {
            Calculator calculator = new Calculator();

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => calculator.Divide(100000000000000, 12));
        }

        [TestMethod]
        public void WertebereichRechts()
        {
            Calculator calculator = new Calculator();

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => calculator.Divide(12, 100000000000000));
        }
    }
}
