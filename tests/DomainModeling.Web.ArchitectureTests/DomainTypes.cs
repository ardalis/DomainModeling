using DomainModeling.Web.Endpoints.EncapsulatedV2;
using Mono.Cecil;
using NetArchTest.Rules;

namespace DomainModeling.Web.ArchitectureTests;

/// <summary>
/// Selects the EncapsulatedV2 domain types that the architecture rules apply to.
/// </summary>
internal static class DomainTypes
{
  private static readonly string Namespace = typeof(Project).Namespace!;

  public static PredicateList Entities() =>
    Types.InAssembly(typeof(Project).Assembly)
      .That().ResideInNamespace(Namespace)
      .And().Inherit(typeof(EntityBase));

  public static PredicateList ChildEntities() =>
    Entities().And().DoNotImplementInterface(typeof(IAggregateRoot));

  public static PredicateList ValueObjects() =>
    Types.InAssembly(typeof(Project).Assembly)
      .That().ResideInNamespace(Namespace)
      .And().MeetCustomRule(new IsVogenValueObject());

  private sealed class IsVogenValueObject : ICustomRule
  {
    public bool MeetsRule(TypeDefinition type) =>
      type.CustomAttributes.Any(a => a.AttributeType.Name.StartsWith("ValueObjectAttribute"));
  }
}
