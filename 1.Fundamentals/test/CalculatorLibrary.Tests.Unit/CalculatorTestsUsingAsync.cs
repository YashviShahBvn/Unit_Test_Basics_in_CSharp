using System;
using System.Collections.Generic;
using System.Text;
using Xunit.Abstractions;

namespace CalculatorLibrary.Tests.Unit
{
    public class CalculatorTestsUsingAsync : IAsyncLifetime
    {
        private readonly Calculator _sut = new(); 
        private readonly ITestOutputHelper _outputHelper;

        public CalculatorTestsUsingAsync(ITestOutputHelper outputHelper)
        {
            _outputHelper = outputHelper;
            _outputHelper.WriteLine("Hello from ctor");
        }

        [Fact]
        public void Add_ShouldAddTwoNumbers_WhenNumbersAreIntegrers()
        {
            // Act
            var result = _sut.Add(5, 4);

            // Assert
            Assert.Equal(9, result);
            _outputHelper.WriteLine("Add_ShouldAddTwoNumbers_WhenNumbersAreIntegrers executed successfully.");
        }

        public async Task DisposeAsync()
        {
            _outputHelper.WriteLine("Hello from DisposeAsync");
            await Task.Delay(10);
        }

        public async Task InitializeAsync()
        {
            _outputHelper.WriteLine("Hello from InitializeAsync");
            await Task.Delay(10);
        }
    }
}
