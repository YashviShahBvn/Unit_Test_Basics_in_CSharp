using System;
using System.Collections.Generic;
using System.Text;
using CalculatorLibrary;

namespace TestProject1
{
    public class Tests
    {
        [Fact]
        public void TestAdd()
        {
            var calculator = new Calculator();
            var result = calculator.Add(5, 4);
            Assert.Equal(9, result);

        }
    }
}
