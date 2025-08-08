using NUnit.Framework;
using MathsApp.Services;

namespace MathsApp.Tests.NUnit
{
    [TestFixture]
    public class CalculatorServiceTests
    {
        private CalculatorService _calculator;

        [SetUp]
        public void Setup()
        {
            _calculator = new CalculatorService();
        }

        [Test]
        public void Add_ReturnsCorrectSum()
        {
            var result = _calculator.Add(3, 4);
            Assert.That(result, Is.EqualTo(7));
        }

        [Test]
        public void Multiply_ReturnsCorrectProduct()
        {
            var result = _calculator.Multiply(5, 2);
            Assert.That(result, Is.EqualTo(10));
        }

        [Test]
        public void Divide_ByZero_ThrowsException()
        {
            Assert.Throws<System.DivideByZeroException>(() => _calculator.Divide(10, 0));
        }
    }
}