using Mono.Cecil;
using NetArchTest.Rules;

namespace DomainModeling.Web.ArchitectureTests;

/// <summary>
/// Checks NetArchTest doesn't have built in. Each one inspects the compiled type with Mono.Cecil.
/// </summary>
internal static class CustomRules
{
  // Rule 1 (Private setters)
  public sealed class HaveNoPublicSetters : ICustomRule
  {
    public bool MeetsRule(TypeDefinition type) =>
      type.Properties.All(p => p.SetMethod is null || !p.SetMethod.IsPublic);
  }

  // Rule 3 (Always-valid construction) + Rule 4 (Factory methods)
  public sealed class HaveNoPublicConstructors : ICustomRule
  {
    public bool MeetsRule(TypeDefinition type) =>
      type.Methods.Where(m => m.IsConstructor && !m.IsStatic).All(m => !m.IsPublic);
  }

  // Rule 5 (Encapsulated collections)
  public sealed class ExposeNoMutableCollections : ICustomRule
  {
    private static readonly string[] MutableCollectionTypes =
      ["List`1", "IList`1", "ICollection`1", "Collection`1", "HashSet`1", "ISet`1", "Dictionary`2", "IDictionary`2"];

    public bool MeetsRule(TypeDefinition type) =>
      type.Properties
        .Where(p => p.GetMethod is { IsPublic: true })
        .All(p => !MutableCollectionTypes.Contains(p.PropertyType.Name));
  }

  // Rule 6 (The aggregate root guards its children)
  public sealed class HaveNoPublicBehaviorMethods : ICustomRule
  {
    public bool MeetsRule(TypeDefinition type) =>
      type.Methods
        .Where(m => m.IsPublic && !m.IsConstructor && !m.IsGetter)
        .All(m => m.IsSetter); // setters are covered by HaveNoPublicSetters
  }

  // Rule 8 (Strongly-typed IDs)
  public sealed class HaveStronglyTypedId : ICustomRule
  {
    private static readonly string[] PrimitiveIdTypes = ["System.Int32", "System.Int64", "System.Guid", "System.String"];

    public bool MeetsRule(TypeDefinition type) =>
      type.Properties.SingleOrDefault(p => p.Name == "Id") is { } id
        && !PrimitiveIdTypes.Contains(id.PropertyType.FullName);
  }
}
