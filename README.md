# CalculatorLibrary.Tests.Unit

This test project contains unit tests for the `CalculatorLibrary` using xUnit. It documents naming conventions and testing practices used across the project.

## Purpose
- Provide isolated unit tests for `CalculatorLibrary` types (example: `Calculator`).

## Naming conventions
- Project: use the tested project name with a `.Tests.<Type>` suffix. Example: `CalculatorLibrary.Tests.Unit`.
- Test class: match the class being tested with a `Tests` suffix. Example: `CalculatorTests` for the `Calculator` class.
- Test method: use the format `<Method>_<ExpectedBehavior>_<WhenCondition>`. Example from the project: `Add_ShouldAddTwoNumbers_WhenNumbersAreIntegrers`.

## Test structure and patterns
- Follow Arrange, Act, Assert structure in each test.
- Use a `private readonly` field for the SUT (System Under Test), e.g. `private readonly Calculator _sut = new();` to avoid repeating construction.
- Mark test methods with the xUnit attribute: `[Fact]`.

## xUnit behavior
- xUnit creates a new instance of the test class for every test method. Tests should therefore avoid relying on shared mutable state between tests.

## Example commands
- Run tests: `dotnet test` from the project folder containing `CalculatorLibrary.Tests.Unit.csproj`.

## Notes
- Keep tests small, focused, and independent.
- Use clear method naming to describe the behavior under test and the scenario.
