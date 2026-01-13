using System;
using System.Collections.Generic;
using System.Text;
using CalculatorLibrary;

namespace CalculatorLibrary.Tests.Unit
{
    public class CalculatorTests
    {
        private readonly Calculator _sut = new ();
        // SUT = System Under Test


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
        }
    }
}