using System.Runtime.InteropServices.Marshalling;

namespace MoqedCalculator
{
    public class Calculator : ICalculator
    {
        public Calculator()
        {
        }
        
        public void WertebereichUeberschritten(double left, double right)
        {
            if (left > 10000000000000 || right > 10000000000000)
            {
                throw new ArgumentOutOfRangeException();
            }
        }

        public double Add(double left, double right)
        {
            throw new NotImplementedException();
        }

        public double ConvertChfToUsd(double chf)
        {
            throw new NotImplementedException();
        }

        public double ConvertUsdToChf(double usd)
        {
            throw new NotImplementedException();
        }

        public double Divide(double left, double right)
        {
            WertebereichUeberschritten(left, right);
            if (right == 0)
            {
                throw new DivideByZeroException();
            }
            return left / right;

        }

        public double Multiply(double left, double right)
        {
            throw new NotImplementedException();
        }

        public double Subtract(double left, double right)
        {
            throw new NotImplementedException();
        }
    }
}
