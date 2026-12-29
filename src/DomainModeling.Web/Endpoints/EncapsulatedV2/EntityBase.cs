namespace DomainModeling.Web.Endpoints.EncapsulatedV2;

/// <summary>
/// Holds the domain events an entity has raised. Each entity declares its own strongly-typed Id
/// (Rule 8), so the base class no longer has a public, settable int Id.
/// </summary>
public abstract class EntityBase
{
  private readonly List<DomainEventBase> _events = new();
  internal IEnumerable<DomainEventBase> Events => _events.AsReadOnly();

  // Rule 10 (Domain events): only the entity itself can raise events.
  protected void RegisterDomainEvent(DomainEventBase domainEvent) => _events.Add(domainEvent);
  internal void ClearDomainEvents() => _events.Clear();
}
