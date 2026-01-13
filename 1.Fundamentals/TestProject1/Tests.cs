using System;
using System.Collections.Generic;
using System.Text;
using CalculatorLibrary;


// Naming Convention
// Project
// Test Project name should be the same as the Project being tested with "Tests" suffix along with type of test done.
// Format: <<ProjectBeingTestedName>>.Tests.[Unit/Integration/etc]
//
// Class
// Test class name should be the same as the class being tested with "Tests" suffix.
// Format: <<ClassBeingTestedName>>Tests

// Method
// Test method name should be in the format describing the method being tested, the expected behavior, and the condition under which it is being tested.
// Format: <<MethodBeingTestedName>>_<<ShouldBehave>>_<<WhenCondition>>
namespace CalculatorLibrary.Tests.Unit
{
    public class CalculatorTests
    {
        [Fact] //Used to discover and run the test method (Check Test Explorer)
        public void Add_ShouldAddTwoNumbers_WhenNumbersAreIntegrers()
        {
            var calculator = new Calculator();
            var result = calculator.Add(5, 4);
            Assert.Equal(9, result);
        }
    }
}
    