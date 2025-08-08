using Xunit;
using MathsApp.Services;

namespace MathsApp.Tests
{
    public class CalculatorServiceTests
    {
        [Fact]
        public void Add_ReturnsCorrectSum()
        {
            var calculator = new CalculatorService();
            int result = calculator.Add(2, 3);
            Assert.Equal(5, result);
        }

        [Fact]
        public void Divide_ByZero_ThrowsException()
        {
            var calculator = new CalculatorService();
            Assert.Throws<DivideByZeroException>(() => calculator.Divide(10, 0));
        }
    }
}