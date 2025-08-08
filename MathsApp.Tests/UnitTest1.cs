using Microsoft.VisualStudio.TestTools.UnitTesting;
using MathsApp.Services;

namespace MathsApp.Tests
{
    [TestClass]
    public class CalculatorServiceTests
    {
        [TestMethod]
        public void Add_ReturnsCorrectSum()
        {
            var calculator = new CalculatorService();
            int result = calculator.Add(2, 3);
            Assert.AreEqual(5, result);
        }

        [TestMethod]
        [ExpectedException(typeof(DivideByZeroException))]
        public void Divide_ByZero_ThrowsException()
        {
            var calculator = new CalculatorService();
            calculator.Divide(5, 0);
        }
    }
}