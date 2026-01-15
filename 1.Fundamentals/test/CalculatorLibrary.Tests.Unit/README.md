# CalculatorLibrary.Tests.Unit

This test project contains unit tests for the `CalculatorLibrary` using xUnit. It documents naming conventions, testing practices, and the lifecycle for asynchronous test fixtures used in the project.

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

## Asynchronous tests and lifecycle (`IAsyncLifetime`)
- Use `IAsyncLifetime` on a test class when you need async setup/teardown for each test instance. Implement the two methods:
  - `Task InitializeAsync()` — runs after the test class constructor and before the test method.
  - `Task DisposeAsync()` — runs after the test method completes.
- Sequence of calls for each test when `IAsyncLifetime` is implemented on the test class:
  1. Constructor (`.ctor`) is executed.
  2. `InitializeAsync()` is awaited.
  3. Test method (e.g. a `[Fact]`) is executed.
  4. `DisposeAsync()` is awaited.

Example using `CalculatorTestsUsingAsync` in this project (messages written via `ITestOutputHelper`):

- Constructor writes: `Hello from ctor`
- `InitializeAsync()` writes: `Hello from InitializeAsync`
- Test method writes: `Add_ShouldAddTwoNumbers_WhenNumbersAreIntegrers executed successfully.`
- `DisposeAsync()` writes: `Hello from DisposeAsync`

Notes:
- Because xUnit creates a new test class instance per test, the constructor and both async lifecycle methods run for each test method execution.
- Use `ITestOutputHelper` to capture test output; do not use `Console.WriteLine` for test logging in xUnit if you want the output to be associated with the test run.

## Parameterized tests (`[Theory]` and `[InlineData]`)
- Use `[Theory]` for data-driven tests where the same assertion should run with different input values.
- Supply test data with attributes such as `[InlineData(...)]`. Each `InlineData` attribute represents one test case and its values map to the test method parameters.
- Example from `CalculatorTestsParameterised`:
  - The test method signature: `public void Add_ShouldAddTwoNumbers_WhenNumbersAreIntegrers(int a, int b, int expected)`
  - Each `[InlineData(a, b, expected)]` runs the test once with those arguments (e.g. `[InlineData(5, 4, 9)]`).
- Benefits: reduces duplication, makes it easy to add more cases, and clearly communicates expected inputs and outputs.
- Each `[InlineData]` attribute is discovered as a separate test case by test runners (e.g. Test Explorer) — you will see one test per `InlineData` entry.
- Other data sources: use `[MemberData]` or `[ClassData]` when you need to provide complex or computed test data.

## Example commands
- Run tests: `dotnet test` from the project folder containing `CalculatorLibrary.Tests.Unit.csproj`.

## Notes
- Keep tests small, focused, and independent.
- Use clear method naming to describe the behavior under test and the scenario.
