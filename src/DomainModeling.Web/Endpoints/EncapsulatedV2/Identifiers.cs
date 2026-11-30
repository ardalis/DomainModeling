using Vogen;

namespace DomainModeling.Web.Endpoints.EncapsulatedV2;

// Rule 8 (Strongly-typed IDs): a ProjectId can never be passed where a ToDoItemId is expected,
// even though both are stored as ints. The compiler catches the mix-up instead of a bug report.
// "Unassigned" is the sentinel for an entity that hasn't been saved yet (the database generates the real value).
// From/TryFrom validate ids that come from callers. Values coming back from EF Core skip validation,
// because EF Core uses temporary negative ids while it tracks new entities.
[ValueObject<int>(
  conversions: Conversions.SystemTextJson | Conversions.EfCoreValueConverter,
  deserializationStrictness: DeserializationStrictness.AllowAnything)]
[Instance("Unassigned", 0)]
public readonly partial struct ProjectId
{
  private static Validation Validate(int value) =>
    value > 0 ? Validation.Ok : Validation.Invalid("A project id must be positive.");
}

// Rule 8 (Strongly-typed IDs): see ProjectId.
[ValueObject<int>(
  conversions: Conversions.SystemTextJson | Conversions.EfCoreValueConverter,
  deserializationStrictness: DeserializationStrictness.AllowAnything)]
[Instance("Unassigned", 0)]
public readonly partial struct ToDoItemId
{
  private static Validation Validate(int value) =>
    value > 0 ? Validation.Ok : Validation.Invalid("A to-do item id must be positive.");
}
