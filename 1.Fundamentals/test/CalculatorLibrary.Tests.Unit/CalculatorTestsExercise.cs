using System;
using System.Collections.Generic;
using System.Text;
using CalculatorLibrary;
using Xunit.Abstractions;

namespace CalculatorLibrary.Tests.Unit
{
    public class CalculatorTestsExercise
    {
        private readonly Calculator _sut = new();

        [Theory]
        [InlineData(5, 5, 10)]
        [InlineData(-5, 5, 0)]
        [InlineData(-15, -5, -20)]
        public void Add_ShouldAddTwoNumbers_WhenNumbersAreIntegrers(int a, int b, int expected)
        {
            // Act
            var result = _sut.Add(a, b);

            // Assert
            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData(5, 5, 0)]
        [InlineData(15, 5, 10)]
        [InlineData(-5, -5, 0)]
        [InlineData(-15, -5, -10)]
        [InlineData(5, 10, -5)]
        public void Subtract_ShouldSubtractTwoNumbers_WhenNumbersAreIntegrers(int a, int b, int expected)
        {
            // Act
            var result = _sut.Subtract(a, b);

            // Assert
            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData(5, 5, 25)]
        [InlineData(50, 0, 0)]
        [InlineData(-5, 5, -25)]
        public void Multiply_ShouldMultiplyTwoNumbers_WhenNumbersAreIntegrers(int a, int b, int expected)
        {
            // Act
            var result = _sut.Multiply(a, b);
            // Assert
            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData(5, 5, 1)]
        [InlineData(15, 5, 3)]
        public void Divide_ShouldDivideTwoNumbers_WhenNumbersAreIntegrers(int a, int b, int expected)
        {
            // Act
            var result = _sut.Divide(a, b);
            // Assert
            Assert.Equal(expected, result);
        }
    }
}