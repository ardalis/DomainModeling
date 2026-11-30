using Vogen;

namespace DomainModeling.Web.Endpoints.EncapsulatedV2;

// Rule 9 (Value objects over primitives): the rules for a valid project name live here, once.
// Project never needs a guard clause for its name, because an invalid ProjectName can't exist.
// Vogen value objects are immutable, so a name can't be made invalid after it is validated.
[ValueObject<string>(conversions: Conversions.SystemTextJson | Conversions.EfCoreValueConverter)]
public readonly partial struct ProjectName
{
  public const int MaxLength = 100;

  private static Validation Validate(string value) =>
    string.IsNullOrWhiteSpace(value) ? Validation.Invalid("A project name is required.")
    : value.Length > MaxLength ? Validation.Invalid($"A project name can't be longer than {MaxLength} characters.")
    : Validation.Ok;

  private static string NormalizeInput(string input) => input?.Trim()!;
}

// Rule 9 (Value objects over primitives): see ProjectName. This replaces the guard clause
// that used to sit in the ToDoItem constructor.
[ValueObject<string>(conversions: Conversions.SystemTextJson | Conversions.EfCoreValueConverter)]
public readonly partial struct ToDoItemName
{
  public const int MaxLength = 200;

  private static Validation Validate(string value) =>
    string.IsNullOrWhiteSpace(value) ? Validation.Invalid("A to-do item name is required.")
    : value.Length > MaxLength ? Validation.Invalid($"A to-do item name can't be longer than {MaxLength} characters.")
    : Validation.Ok;

  private static string NormalizeInput(string input) => input?.Trim()!;

  public bool IsSameNameAs(ToDoItemName other) =>
    string.Equals(Value, other.Value, StringComparison.OrdinalIgnoreCase);
}
