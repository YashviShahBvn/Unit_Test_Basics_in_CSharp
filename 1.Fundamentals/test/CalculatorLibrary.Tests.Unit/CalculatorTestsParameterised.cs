using System;
using System.Collections.Generic;
using System.Text;
using CalculatorLibrary;
using Xunit.Abstractions;

namespace CalculatorLibrary.Tests.Unit
{
    public class CalculatorTestsParameterised
    {
        private readonly Calculator _sut = new ();         

        [Theory] // To skip entire Theory use [Theory(Skip="reason")] example [Theory(Skip="Skipping for demo")]
        [InlineData(5, 4, 9)]
        [InlineData(-10, -15, -25, Skip = "Skipping for demo")]
        [InlineData(-5, 5, 0)]
        public void Add_ShouldAddTwoNumbers_WhenNumbersAreIntegrers(int a, int b, int expected)
        {            
            // Act
            var result = _sut.Add(a, b);

            // Assert
            Assert.Equal(expected, result);            
        }

        [Fact(Skip="Skipping for test")]
        public void Subtract_ShouldSubtractTwoNumbers_WhenNumbersAreIntegrers()
        {
            // Act
            var result = _sut.Subtract(10,5);

            // Assert
            Assert.Equal(5, result);
        }        
    }
}