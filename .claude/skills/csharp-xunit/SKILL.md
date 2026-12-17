---
name: csharp-xunit
description: Best practices and workflow for every unit test in this ASP.NET Core Web API, written with xUnit and Moq, including data-driven tests with [Theory]. Use this skill whenever the user asks to write, add, fix, extend or review tests, unit tests, test cases or a test class for any layer (controllers, services, repositories, the AutoMapper profile or DTO validation), e.g. "test the UsersController", "add tests for OrdersService", "check the mappings with a test", "what tests are missing?", even if they don't say "xUnit" or "unit test".
---

# xUnit unit tests

Help the user write effective unit tests with xUnit, covering both standard and data-driven tests, in every layer of this solution. Also follow `.claude/rules/clean-code.md`.

## Workflow

1. **Read the class under test** and the interfaces it depends on, so the tests describe what the code really does.
2. **Plan the test cases and show them to the user before writing any file.** The user wants to review tests first. List each test name with one line on what it checks, or show the full test class if it is short. Wait for approval or changes.
3. **Before changing, overwriting or deleting an existing test file, explain the change first** (which tests, what changes and why) in a message, then make the edit. The `protect-tests.sh` hook makes Claude Code ask the user to approve every such change.
4. **Don't change production code on your own.** If a class can't be tested as is (for example, it creates a dependency with `new` or keeps it in a `static` field), explain the problem, propose the smallest fix and wait for approval.
5. **Write the tests, then run them** with `dotnet test` and fix failing tests. If a test fails because the production code has a bug, report the bug instead of changing the test to match it.
6. **Summarize**: the tests added, what each covers, and the test results.

## Project setup

- All tests live in one project, `WebApi.Tests`, with a folder per layer: `Controllers/`, `Services/`, `Repositories/Unit/`, `Repositories/Integration/`, and shared helpers in `TestHelpers/`. Don't create new test projects.
- Packages: `Microsoft.NET.Test.Sdk`, `xunit`, `xunit.runner.visualstudio`, `Moq`.
- One test class per class under test, named `[ClassName]Tests`, in a folder that mirrors the source (`Controllers/`, `Mapping/`).
- Run everything with `dotnet test WebApi.slnx`. Run one class or one test with `--filter "FullyQualifiedName~UsersControllerTests"`.

## What to test in each layer

### Controllers (`WebApi.Tests/Controllers/`)
- Mock the service interfaces (`IUsersService`, `IProductsService`, ...) with Moq.
- Use the **real** AutoMapper profile (`WebApi.AutoMapping`), because the mapping is part of what the controller returns. Share it through one helper:
  ```csharp
  public static class MapperFactory
  {
      public static IMapper Create() =>
          new MapperConfiguration(configuration => configuration.AddProfile<AutoMapping>()).CreateMapper();
  }
  ```
- Build configuration in memory: `new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?> { ["passwordStrength"] = "3" }).Build()`. Use `NullLogger<T>.Instance` for loggers.
- For `ActionResult<T>`, check `result.Value` when the action returns the DTO directly, and `result.Result` when it returns `Ok(...)`, `NoContent()`, `BadRequest(...)`, `CreatedAtAction(...)` and so on. Check the result type, the DTO and, for `CreatedAtAction`, the action name and route values.

### Services (`WebApi.Tests/Services/`)
- Unit tests only; services get no integration tests.
- Mock the repository interfaces (`IUsersRepository`, `IOrdersRepository`, ...).
- Test the business rules, e.g. a duplicate email throws and the repository's `Post` is never called.
- Use `Verify(..., Times.Once)` / `Times.Never` when the call to the repository is the behavior being tested.
- A service with no dependencies, like `PasswordsService` (zxcvbn), is tested directly with real inputs (a weak and a strong password).

### Repositories (`WebApi.Tests/Repositories/`)
- Two test files per repository:
  - `Unit/<X>RepositoryTests`: EF Core InMemory through `TestHelpers/InMemoryContextFactory.Create()`, a new database per test.
  - `Integration/<X>RepositoryIntegrationTests`: SQL Server test database. Inherit `DatabaseTestBase` (each test runs in a rolled-back transaction), add `[Collection(StoreTestDatabaseCollection.Name)]` and `[Trait("Category", "Integration")]`.
- Seed the data each test needs in its Arrange section, then call `ChangeTracker.Clear()` / `ClearTracking()` so queries really read from the database.

### AutoMapper profile
- Keep one test that validates the whole profile, so a broken mapping fails the build of tests instead of the running API:
  ```csharp
  [Fact]
  public void AutoMapping_Configuration_IsValid()
  {
      var configuration = new MapperConfiguration(config => config.AddProfile<AutoMapping>());

      configuration.AssertConfigurationIsValid();
  }
  ```
- Add focused tests for flattened or computed fields, such as `CategoryName` from `Product.Category` and `ProductName`/`Price` from `OrderItem.Product`.

### DTO validation
- Test validation attributes (`[Required]`, `[EmailAddress]`) with `Validator.TryValidateObject(dto, new ValidationContext(dto), results, validateAllProperties: true)`.

## Test structure

- No test class attributes are needed (unlike MSTest/NUnit).
- Use `[Fact]` for a single case and `[Theory]` for data-driven tests.
- Follow Arrange-Act-Assert, separated by blank lines.
- Name tests `MethodName_Scenario_ExpectedBehavior` (e.g. `Post_WeakPassword_ReturnsBadRequest`).
- Use the constructor for setup and `IDisposable.Dispose()` for teardown.
- Use `IClassFixture<T>` for context shared within a class, and `ICollectionFixture<T>` for context shared between classes.
- Put repeated test data in small private helpers (`CreateUser(id)`, `CreateUserDto()`) and named constants, not magic values.
- Test the current behavior (e.g. `NoContentResult` when an item isn't found) unless the user asks to change it.

## Standard tests

- Each test checks one behavior; don't test several behaviors in one method.
- Include only the assertions needed for that case.
- Tests are independent and can run in any order. Never share mutable state between tests.
- Cover the success path, every error or validation branch, and boundary values (e.g. a score exactly equal to the minimum).

## Data-driven tests

- Use `[Theory]` with `[InlineData]` for simple values:
  ```csharp
  [Theory]
  [InlineData(0)]
  [InlineData(1)]
  [InlineData(2)]
  public async Task Post_PasswordBelowMinimum_ReturnsBadRequest(int passwordScore) { ... }
  ```
- Use `[MemberData]` (a static property or method) for complex objects, and `[ClassData]` for data reused across classes.
- Give theory parameters meaningful names.

## Assertions

- `Assert.Equal` for value equality, `Assert.Same` for reference equality.
- `Assert.True` / `Assert.False` for boolean conditions.
- `Assert.Contains` / `Assert.DoesNotContain` / `Assert.Collection` for collections.
- `Assert.Matches` / `Assert.DoesNotMatch` for regex patterns.
- `Assert.IsType<T>` to check and cast a result.
- `Assert.Throws<T>` or `await Assert.ThrowsAsync<T>` for exceptions.

## Mocking and isolation

- Mock dependencies through their interfaces with Moq.
- Use `Setup(...).ReturnsAsync(...)` / `ThrowsAsync(...)` for async methods, and `Returns(Task.CompletedTask)` for a plain `Task`.
- Use `It.Is<T>(predicate)` to check what was passed to a dependency, such as the entity mapped from a DTO.

## Test organization

- Group tests in a class by the method under test, with a short comment header per method.
- Use `[Trait("Category", "Unit")]` when filtering by category is useful.
- Use `ITestOutputHelper` for test diagnostics.
- Skip a test only with a reason: `[Fact(Skip = "reason")]`.
