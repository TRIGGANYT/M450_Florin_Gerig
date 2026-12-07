using Moq;
using MoqedCalculator;

namespace RechnerTest
{
    [TestClass]
    public sealed class AusdruckTests
    {
        private const string Ausdrucksmuster = @"^\s*\d+(\.\d+)?\s*(\+|\-|\*|\/)\s*\d+(\.\d+)?$";

        [TestMethod]
        [DataRow("2+3", 5d)]
        [DataRow("  3.5 * 2", 7d)]
        [DataRow("8 / 2", 4d)]
        [DataRow("10 - 3", 7d)]
        public void EvalValidiertVorDerAuswertungUndGibtDasErgebnisZurueck(string expression, double erwartet)
        {
            var evaluator = new Mock<IExpressionEvaluator>(MockBehavior.Strict);
            var sequence = new MockSequence();
            evaluator.InSequence(sequence).Setup(e => e.ExpressionValidate(It.IsRegex(Ausdrucksmuster))).Returns(true);
            evaluator.InSequence(sequence).Setup(e => e.ExpressionEvaluate(expression)).Returns(erwartet);
            var calculator = new Calculator(Mock.Of<IExchangeRateProvider>(), evaluator.Object);

            double ergebnis = calculator.Eval(expression);

            Assert.AreEqual(erwartet, ergebnis);
            evaluator.Verify(e => e.ExpressionValidate(expression), Times.Once());
            evaluator.Verify(e => e.ExpressionEvaluate(expression), Times.Once());
            evaluator.VerifyNoOtherCalls();
        }

        [TestMethod]
        [DataRow("")]
        [DataRow("2 ^ 3")]
        [DataRow("2 +")]
        [DataRow("1 + 2 + 3")]
        public void EvalWirftBeiUngueltigemAusdruckOhneAuswertung(string expression)
        {
            var evaluator = new Mock<IExpressionEvaluator>();
            evaluator.Setup(e => e.ExpressionValidate(It.IsRegex(Ausdrucksmuster))).Returns(true);
            var calculator = new Calculator(Mock.Of<IExchangeRateProvider>(), evaluator.Object);

            var exception = Assert.ThrowsExactly<InvalidArgumentException>(() => calculator.Eval(expression));

            Assert.AreEqual("expression", exception.ParamName);
            evaluator.Verify(e => e.ExpressionValidate(expression), Times.Once());
            evaluator.Verify(e => e.ExpressionEvaluate(It.IsAny<string>()), Times.Never());
            evaluator.VerifyNoOtherCalls();
        }
    }
}
