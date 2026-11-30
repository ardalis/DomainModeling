using NetArchTest.Rules;
using Shouldly;

namespace DomainModeling.Web.ArchitectureTests;

/// <summary>
/// Bonus rule (Architecture tests): the encapsulation rules are checked on every build,
/// so they can't quietly erode as the model changes.
/// </summary>
public class DomainModel_FollowsEncapsulationRules
{
  [Fact]
  public void EntitiesHaveNoPublicSetters()
  {
    // Rule 1 (Private setters)
    var result = DomainTypes.Entities().Should().MeetCustomRule(new CustomRules.HaveNoPublicSetters()).GetResult();

    FailingTypes(result).ShouldBeEmpty();
  }

  [Fact]
  public void ChildEntitiesHaveNoPublicBehaviorMethods()
  {
    // Rule 2 (Intention-revealing behavior methods) are public on the root only.
    // Rule 6 (The aggregate root guards its children): a child's methods are internal, so changes go through the root.
    var result = DomainTypes.ChildEntities().Should().MeetCustomRule(new CustomRules.HaveNoPublicBehaviorMethods()).GetResult();

    FailingTypes(result).ShouldBeEmpty();
  }

  [Fact]
  public void EntitiesHaveNoPublicConstructors()
  {
    // Rule 3 (Always-valid construction) + Rule 4 (Factory methods): new entities come from factory methods
    // (Project.Create, Project.AddItem), never from a public constructor.
    var result = DomainTypes.Entities().Should().MeetCustomRule(new CustomRules.HaveNoPublicConstructors()).GetResult();

    FailingTypes(result).ShouldBeEmpty();
  }

  [Fact]
  public void EntitiesExposeNoMutableCollections()
  {
    // Rule 5 (Encapsulated collections)
    var result = DomainTypes.Entities().Should().MeetCustomRule(new CustomRules.ExposeNoMutableCollections()).GetResult();

    FailingTypes(result).ShouldBeEmpty();
  }

  [Fact]
  public void EntitiesHaveStronglyTypedIds()
  {
    // Rule 8 (Strongly-typed IDs)
    var result = DomainTypes.Entities().Should().MeetCustomRule(new CustomRules.HaveStronglyTypedId()).GetResult();

    FailingTypes(result).ShouldBeEmpty();
  }

  [Fact]
  public void ValueObjectsAreImmutable()
  {
    // Rule 9 (Value objects over primitives): validation in a value object only holds if it can't change afterwards.
    var result = DomainTypes.ValueObjects().Should().BeImmutable().GetResult();

    FailingTypes(result).ShouldBeEmpty();
  }

  [Fact]
  public void EntitiesAreSealed()
  {
    // Closing extension points: a subclass could override behavior and get around the invariants.
    var result = DomainTypes.Entities().Should().BeSealed().GetResult();

    FailingTypes(result).ShouldBeEmpty();
  }

  private static IEnumerable<string> FailingTypes(NetArchTest.Rules.TestResult result) => result.FailingTypeNames ?? [];
}
