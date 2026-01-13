using System;
using System.Collections.Generic;
using System.Text;
using CalculatorLibrary;
using Xunit.Abstractions;

namespace CalculatorLibrary.Tests.Unit
{
    public class CalculatorTests : IDisposable
    {
        private readonly Calculator _sut = new (); // SUT = System Under Test
        private readonly ITestOutputHelper _outputHelper; // Used to write output to the test results

        // Setup geos here
        public CalculatorTests(ITestOutputHelper outputHelper)
        {
            _outputHelper = outputHelper;
            _outputHelper.WriteLine("Setting up resources...");
        }

        [Fact] //Used to discover and run the test method (Check Test Explorer)
        public void Add_ShouldAddTwoNumbers_WhenNumbersAreIntegrers()
        {
            // Need such boundaries for complete Arrange, Act, Assert structure
            // Arrange
            //var calculator = new Calculator(); --> Moved to class level as SUT

            // Act
            var result = _sut.Add(5, 4);

            // Assert
            Assert.Equal(9, result);
            _outputHelper.WriteLine("Add_ShouldAddTwoNumbers_WhenNumbersAreIntegrers executed successfully.");
        }

        [Fact]
        public void Subtract_ShouldSubtractTwoNumbers_WhenNumbersAreIntegrers()
        {
            // Act
            var result = _sut.Subtract(10,5);

            // Assert
            Assert.Equal(5, result);
            _outputHelper.WriteLine("Subtract_ShouldSubtractTwoNumbers_WhenNumbersAreIntegrers executed successfully.");
        }

        // Teardown goes here
        public void Dispose()
        {
            _outputHelper.WriteLine("Disposing resources...");
        }
    }
}