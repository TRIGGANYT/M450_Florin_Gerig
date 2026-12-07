namespace MoqedCalculator
{
    public sealed class InvalidArgumentException : ArgumentException
    {
        public InvalidArgumentException(string message, string paramName) : base(message, paramName)
        {
        }
    }
}
